using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CodigoPostal.ViewModels
{
    internal class CodigoPostalViewModel : INotifyPropertyChanged
    {
        private string _pais;
        private string _estado;
        private string _direccion;

        public string Pais
        {
            get => _pais;
            set
            {
                _pais = value;
                OnPropertyChanged();
            }
        }
        public string Estado
        {
            get => _estado;
            set
            {
                _estado = value;
                OnPropertyChanged();
            }
        }
        public string Direccion
        {
            get => _direccion;
            set
            {
                _direccion = value;
                OnPropertyChanged();
            }
        }

        public ICommand BuscarCommand { get; }
        public ICommand BuscarConLocalizacionCommand { get; }

        public CodigoPostalViewModel()
        {
            BuscarCommand = new Command(OnBuscar);
            BuscarConLocalizacionCommand = new Command(OnBuscarConLocalizacion);
        }

        private void OnBuscar()
        {

        }

        private void OnBuscarConLocalizacion()
        {

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
