namespace Module10.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        BindingContext = App.ContactsVM;
    }
}
