
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace EliminarElementos.ViewModels
{
    /*public class EliminarElementosViewModel
    {
    }*/
    public class ElementoSugerido
    {
        public string Titulo { get; set; }
        public string Subtitulo { get; set; }
        public string Icono { get; set; }
    }

    public class ServicioAlmacenamiento
    {
        public string Nombre { get; set; }
        public string Icono { get; set; }
    }

    public class EliminarElementosViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ElementoSugerido> ElementosSugeridos { get; set; }
        public ObservableCollection<ServicioAlmacenamiento> Servicios { get; set; }
        public ICommand RevisarCommand { get; }
        public EliminarElementosViewModel()
        {
            ElementosSugeridos = new ObservableCollection<ElementoSugerido>
            {
                new ElementoSugerido
                {
                    Titulo = "Fotos y videos Grandes",
                    Subtitulo = "12 GB+\nRevisar",
                    Icono = "icon_photos.png"
                },
                new ElementoSugerido
                {
                    Titulo = "Archivos grandes de Drive",
                    Subtitulo = "3GB\nRevisar",
                    Icono = "icon_drive.png"
                },
                new ElementoSugerido
                {
                    Titulo = "Correos en la papelera",
                    Subtitulo = "620 kB\nRevisar",
                    Icono = "icon_trash.png"
                }
            };

            Servicios = new ObservableCollection<ServicioAlmacenamiento>
            {
                new ServicioAlmacenamiento
                {
                    Nombre= "Google Fotos",
                    Icono = "icon_google_photos.png"
                }
            };

            RevisarCommand = new Command<ElementoSugerido>(OnRevisar);
        }

        private void OnRevisar(ElementoSugerido elemento)
        {
         
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
