using Todo.Enums;
namespace Todo.Models
{
    public class Todos
    {
        public string? Libelle { get; set; }

        public string? Description { get; set; }

        public DateTime DateLimite { get; set; }
        public State Statut { get; set; } //TODO,DOING,DONE
    }
}
