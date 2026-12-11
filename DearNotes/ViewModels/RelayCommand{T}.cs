using System;
using System.Windows.Input;

namespace DearNotes.ViewModels
{
    /// <summary>
    /// Comando que recebe o <c>CommandParameter</c> da View já tipado;
    /// parâmetros de outro tipo são ignorados.
    /// </summary>
    public sealed class RelayCommand<T> : ICommand
    {
        private readonly Action<T> execute;

        public RelayCommand(Action<T> execute)
        {
            ArgumentNullException.ThrowIfNull(execute);

            this.execute = execute;
        }

        // Sem condição de execução, o estado do comando nunca muda.
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter)
        {
            return parameter is T;
        }

        public void Execute(object? parameter)
        {
            if (parameter is T value)
            {
                execute(value);
            }
        }
    }
}
