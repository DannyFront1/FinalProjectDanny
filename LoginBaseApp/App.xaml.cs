using LoginBaseApp.Models;
using LoginBaseApp.Service;
using Microsoft.Maui.Controls;
using LoginBaseApp.Views;

namespace LoginBaseApp
{
  public partial class App : Application
  {
    public User? CurrentUser { get; set; }
    Page firstpage;
    IApplicationService _db;
    Task loadSampleData;
  
    public App(IServiceProvider serviceProvider)
    {
      InitializeComponent();

      _db = serviceProvider.GetService<IApplicationService>();
      loadSampleData = LoadSampleDataAsync();

     
      this.firstpage = serviceProvider.GetService<LoginPage>();
      
    }

        private async Task? LoadSampleDataAsync()
        {
            try
            {
                await _db.LoadSampleDataAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // Use MainPage's DisplayAlert if available, or log the error.
                // Here, we simply log or handle the error as DisplayAlert is not accessible.
                System.Diagnostics.Debug.WriteLine($"Alert: You have been alerted. Exception: {ex.Message}");
            }
        }
    protected override Window CreateWindow(IActivationState? activationState)
    {
      return new Window(firstpage);
    }
  }
}
