using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Models;
using SQLite;

namespace TaskManager.Services
{
    public class TarefasServices
    {
        private readonly SQLiteAsyncConnection _db;

        public TarefasServices(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Tarefas>().Wait();
        }

        public Task<List<Tarefas>> ListarTarefasAsync()
        {
            return _db.Table<Tarefas>().ToListAsync();
        }
        public Task<int> SalvaTarefaAsync(Tarefas tarefa)
        {
            if(tarefa.Id != 0)
            {
                return _db.UpdateAsync(tarefa);
            }
            else
            {
                return _db.InsertAsync(tarefa);
            }

        }

        public Task<int> ApagarTarefaAsync(Tarefas tarefa)
        {
            return _db.DeleteAsync(tarefa);
        }

    }
}
