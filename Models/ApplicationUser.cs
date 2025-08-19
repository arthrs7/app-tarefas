using Microsoft.AspNetCore.Identity;

namespace app_tarefas.Models
{
    // Esta classe herda todos os campos do Identity (Email, Senha, etc)
    // e adiciona um novo campo apenas para o nome visual.
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string? NomeDeExibicao { get; set; }
    }
}