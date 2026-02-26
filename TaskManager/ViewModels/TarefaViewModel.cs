using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using TaskManager.Models;
using TaskManager.Services;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace TaskManager.ViewModels
{
    public class TarefaViewModel: INotifyCollectionChanged
    {
        public event PropertyChangingEventHandler? PropertyChanging;
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        protected void OnPropertyChanged([CallerMemberName] string nome = "")
        {
            PropertyChanging?.Invoke(this, new PropertyChangingEventArgs(nome));
        }
        private string _titulo;
        public string Titulo
        {
            get => _titulo;
            set
            {
                if (_titulo != value)
                {
                    _titulo = value;
                    OnPropertyChanged();
                }
            }
        }

        private Tarefas? _tarefaSelecionada;
        public Tarefas? TarefaSelecionada
        {
            get => _tarefaSelecionada;
            set
            {
                _tarefaSelecionada = value;
                if (value != null)
                {
                   Titulo = value.Titulo ?? "";
                }
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Tarefas> ListaTarefas { get; set; } = new();

        public ICommand SalvarCommand { get; }
        public ICommand ApagarCommand { get; }
        public ICommand CarregarCommand { get; }

        public TarefaViewModel()
        {
            
        }

        private async Task SalvarTarefa()
        {

            var nova = new Tarefas()
            {
                Id = TarefaSelecionada?.Id ?? 0,
                Titulo = Titulo,
                Concluida = false
            };

           await App.TarefasServices.SalvaTarefaAsync(nova);

            await CarregarTarefas();

            Titulo = string.Empty;
            TarefaSelecionada = null;

        }

        private async Task ApagarTarefa()
        {
            if (TarefaSelecionada != null)
            {
                await App.TarefasServices.ApagarTarefaAsync(TarefaSelecionada);
                await CarregarTarefas();
                Titulo = string.Empty;
                TarefaSelecionada = null;
            }
        }

        private async Task CarregarTarefas()
        {
            var tarefas = await App.TarefasServices.ListarTarefasAsync();
            ListaTarefas.Clear();
            foreach (var t in tarefas)
            {
                ListaTarefas.Add(t);
            }
        }

    }
}
