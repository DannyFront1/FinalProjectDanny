using LoginBaseApp.ViewModels;

namespace LoginBaseApp.Views;

public partial class TeamsPage : ContentPage
{
    public TeamsPage(TeamsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var vm = BindingContext as TeamsPageViewModel;
        vm.LoadListCommand.Execute(null);
    }
}
