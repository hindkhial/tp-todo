using System;
using Todo.ViewModels;
using Todo.Models;

namespace Todo.Mappers;

public class TodoMapper
{
    public Todos GetTodoFromTodoAddVM(TodoAddVM vm)
    {
        Todos todo = new Todos();
            todo.Libelle = vm.Libelle;
            todo.DateLimite = vm.DateLimite;
            todo.Description = vm.Description;
            todo.Statut = vm.Statut;
            return todo;
    }
}
