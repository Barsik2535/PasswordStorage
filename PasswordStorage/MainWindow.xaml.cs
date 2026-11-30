using Microsoft.Extensions.DependencyInjection;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace PasswordStorage
{
   
    public partial class MainWindow : Window
    {
        private readonly IEncrypt _encryptService;
        private readonly PasswordDbContext _context;
        public MainWindow(IEncrypt encryptService, PasswordDbContext context)
        {
           
            _encryptService = encryptService;
            _context = context;
            InitializeComponent();
        }

        public void NavigateTo<T>() where T : UserControl //дженерик для переключения между слоями
        {
            var view = App.ServiceProvider.GetRequiredService<T>();
            MainContent.Content = view; 
        }
       
    }
}