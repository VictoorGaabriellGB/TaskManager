using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Text;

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
    }
}
