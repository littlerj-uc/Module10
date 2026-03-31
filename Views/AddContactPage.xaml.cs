namespace Module10.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage()
    {
        InitializeComponent();
        BindingContext = App.ContactsVM;
    }
}
