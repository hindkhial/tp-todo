using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;
using Todo.Enums;

namespace Todo.ViewModels
{
    public class TodoAddVM
    {
        [Required(ErrorMessage = "Libellé est obligatoire")]
        public required string Libelle { get; set; }

        [Required(ErrorMessage = "Description est obligatoire")]
    
        public required string Description { get; set; }

        [DataType(DataType.Date)]

        public DateTime DateLimite { get; set; }
        [Required(ErrorMessage = "Le statut est obligatoire")]
        public State Statut { get; set; } //TODO,DOING,DONE
    }
}