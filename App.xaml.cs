using Module10.ViewModels;
using Module10.Views;

namespace Module10;

public partial class App : Application
{
    public static ContactsViewModel ContactsVM { get; } = new();

    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new ContactsPage());
    }
}