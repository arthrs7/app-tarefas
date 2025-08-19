namespace app_tarefas.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string NomeDeExibicao { get; set; } = string.Empty;
        public int TarefasParaHoje { get; set; }
        public int TarefasAtrasadas { get; set; }
        public int TarefasProximos7Dias { get; set; }
        public int TarefasConcluidas { get; set; }
        public List<Tarefa> ListaTarefasRecentes { get; set; } = new();
        public Dictionary<string, int> TarefasPorTipo { get; set; } = new();
    }
}