using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using app_tarefas.Data;
using app_tarefas.Models; // Garanta que este using existe

var builder = WebApplication.CreateBuilder(args);

// Conexão com o banco
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Serviços
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Altere de IdentityUser para ApplicationUser aqui
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Adicione este bloco ANTES de app.Run();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); // Garante que o BD foi criado

    // Verifica se já existem tipos
    if (!context.Tipos.Any())
    {
        context.Tipos.AddRange(
            new Tipo { Nome = "Trabalho", Descricao = "Tarefas relacionadas ao ambiente profissional." },
            new Tipo { Nome = "Pessoal", Descricao = "Tarefas e compromissos pessoais." },
            new Tipo { Nome = "Estudos", Descricao = "Atividades e prazos acadêmicos." }
        );
        context.SaveChanges();
    }
}

app.Run();
