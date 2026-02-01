using Premios.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Premios.ViewModels
{
    public class ConfiguracionViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<MenuItemModel> MenuPrincipal { get; set; }
        public ObservableCollection<MenuItemModel> MenuSecundario { get; set; }

        public ICommand ItemTappedCommand { get; }

        public ConfiguracionViewModel()
        {
            // Inicializar menú principal
            MenuPrincipal = new ObservableCollection<MenuItemModel>
            {
                new MenuItemModel
                {
                    Titulo = "Premios",
                    Icono = "icon_trophy.png",
                    IconoColor = "#FFD700"
                },
                new MenuItemModel
                {
                    Titulo = "Ajustes",
                    Icono = "icon_settings.png",
                    IconoColor = "#4A90E2"
                },
                new MenuItemModel
                {
                    Titulo = "Cómo se juega",
                    Icono = "icon_help.png",
                    IconoColor = "#FFA500"
                },
                new MenuItemModel
                {
                    Titulo = "Modo de broma",
                    Icono = "icon_joke.png",
                    IconoColor = "#E74C3C"
                },
                new MenuItemModel
                {
                    Titulo = "Puzle de bloques",
                    Icono = "icon_puzzle.png",
                    IconoColor = "#3498DB"
                }
            };

            // Inicializar menú secundario
            MenuSecundario = new ObservableCollection<MenuItemModel>
            {
                new MenuItemModel
                {
                    Titulo = "Ayuda",
                    Icono = "icon_help_circle.png",
                    IconoColor = "#2ECC71"
                },
                new MenuItemModel
                {
                    Titulo = "Acerca del juego",
                    Icono = "icon_info.png",
                    IconoColor = "#3498DB"
                },
                new MenuItemModel
                {
                    Titulo = "Derechos de privacidad",
                    Icono = "icon_privacy.png",
                    IconoColor = "#9B59B6"
                },
                new MenuItemModel
                {
                    Titulo = "Preferencias de privacidad",
                    Icono = "icon_privacy_settings.png",
                    IconoColor = "#1ABC9C"
                }
            };

            ItemTappedCommand = new Command<MenuItemModel>(OnItemTapped);
        }

        private void OnItemTapped(MenuItemModel item)
        {
            // Funcionalidad pendiente
            System.Diagnostics.Debug.WriteLine($"Item seleccionado: {item.Titulo}");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
