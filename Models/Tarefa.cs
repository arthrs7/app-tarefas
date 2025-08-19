// filepath: c:\Users\Alunos\Documents\Arthur 2025 tlgd\Gerenciador de Tarefas Att\app-tarefas\Models\Tarefa.cs
using System.ComponentModel.DataAnnotations;
namespace app_tarefas.Models;

public enum StatusTarefa
{
    AFazer,
    EmAndamento,
    Concluida
}

public class Tarefa
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório")]
    [MinLength(2, ErrorMessage = "Mínimo 2 caracteres.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Título")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Descrição é obrigatório")]
    [MinLength(5, ErrorMessage = "Mínimo 5 caracteres.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Data de Conclusão")]
    public DateTime? DataConclusao { get; set; }

    public int TipoId { get; set; }
    public Tipo? Tipo { get; set; }
    public bool Concluida { get; set; } = false;
    public StatusTarefa Status { get; set; } = StatusTarefa.AFazer;

    // --- LINHA CORRIGIDA ---
    public string UsuarioId { get; set; }
    public ApplicationUser? Usuario { get; set; }
    public Tarefa() { DataCriacao = DateTime.Now; }
}
