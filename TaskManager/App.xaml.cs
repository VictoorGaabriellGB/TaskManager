using Microsoft.Extensions.DependencyInjection;
using TaskManager.Services;

namespace TaskManager
{
    public partial class App : Application
    {
        private static TarefasServices? _tarefaServices;
        public static TarefasServices TarefasServices =>
            _tarefaServices ??= new TarefasServices(Path.Combine(FileSystem.AppDataDirectory, "tarefas.db3"));
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}