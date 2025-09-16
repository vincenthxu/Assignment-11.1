using Database;
using Data_Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Windows;

namespace InventoryWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;
        public App()
        {
            var services = new ServiceCollection();

            services.AddDbContext<BookContext>(options =>
                options.UseSqlite(
                    ConfigurationManager.ConnectionStrings["sqlite"].ConnectionString
                )
            );

            services.AddSingleton<CRUD>();

            services.AddSingleton<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();
        }
        private void OnStartup(object sender, StartupEventArgs e)
        {
            _serviceProvider.GetService<MainWindow>().Show();
        }
    }
}