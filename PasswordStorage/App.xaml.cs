using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using System.Configuration;
using System.Data;
using System.Windows;

namespace PasswordStorage
{
   
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!; //внедряем DI, через провайдер будем получать экземпляры классов
        public static int CurrentUserId { get; set; }
        protected override void OnStartup(StartupEventArgs e)//будем использовать App.cs аналогично progam.cs в asp net 
        {
            var serviceCollection = new ServiceCollection();


            serviceCollection.AddSingleton<IEncrypt, EncryptService>();

            serviceCollection.AddDbContext<PasswordDbContext>();
            
            serviceCollection.AddTransient<MainWindow>();
            serviceCollection.AddTransient<RegistrationView>();
            serviceCollection.AddTransient<LoginView>();
            serviceCollection.AddTransient<AppView>();
            serviceCollection.AddTransient<AdminView>();

            ServiceProvider = serviceCollection.BuildServiceProvider();

            using (var scope = ServiceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<PasswordDbContext>();


                context.Database.Migrate();
            }
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            mainWindow.NavigateTo<LoginView>();
        }
    }

}
