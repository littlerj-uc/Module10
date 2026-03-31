namespace Module10.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage()
    {
        InitializeComponent();
        BindingContext = App.ContactsVM;
    }
}
