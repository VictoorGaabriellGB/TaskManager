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

        private bool _bottomSheetAberto;
        public bool BottomSheetAberto
        {
            get => _bottomSheetAberto;
            set
            {
                if (_bottomSheetAberto != value)
                {
                    _bottomSheetAberto = value;
                    OnPropertyChanged();
                }
            }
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
                    (SalvarCommand as Command)?.ChangeCanExecute();
                }
            }
        }

        private DateTime _dataConcluida = DateTime.Now;
        public DateTime DataConcluida
        {
                       get => _dataConcluida;
            set
            {
                if (_dataConcluida != value)
                {
                    _dataConcluida = value;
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
        public Command AbrirBottomSheetCommand { get; }
        public Command FecharBottomSheetCommand { get; }

        public TarefaViewModel()
        {
            SalvarCommand = new Command(async () => await SalvarTarefa());
            ApagarCommand = new Command(async () => await ApagarTarefa());
            CarregarCommand = new Command(async () => await CarregarTarefas());
            AbrirBottomSheetCommand = new Command(() => BottomSheetAberto = true);
            FecharBottomSheetCommand = new Command(() => BottomSheetAberto = false);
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
            foreach (var tarefa in tarefas)
            {
                ListaTarefas.Add(tarefa);
            }
        }

    }
}
