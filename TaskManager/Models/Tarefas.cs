using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace TaskManager.Models
{
    public class Tarefas
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public DateTime DataConclusao { get; set; }
        public bool Concluida { get; set; }


    }
}
