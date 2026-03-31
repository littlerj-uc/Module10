using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Module10.Views;
using ContactModel = Module10.Models.Contact;

namespace Module10.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    public ObservableCollection<ContactModel> Contacts { get; } = new();

    [ObservableProperty] private string? name;
    [ObservableProperty] private string? email;
    [ObservableProperty] private string? phoneNumber;
    [ObservableProperty] private string? description;

    [ObservableProperty] private ContactModel? selectedContact;

    // ✅ SAVE → go BACK to All Contacts
    [RelayCommand]
    async Task SaveContact()
    {
        Contacts.Add(new ContactModel
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        });

        Name = Email = PhoneNumber = Description = string.Empty;

        // ✅ Go back instead of creating a NEW ContactsPage
        await Application.Current.MainPage.Navigation.PopAsync();
    }

    // ✅ Tap contact → go to details
    [RelayCommand]
    async Task ShowDetails(ContactModel contact)
    {
        if (contact == null)
            return;

        SelectedContact = contact;

        await Application.Current.MainPage.Navigation
            .PushAsync(new ContactDetailsPage());
    }

    // ✅ Explicit back command (optional, but clean)
    [RelayCommand]
    async Task GoToContacts()
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }

    // ✅ From Contacts → Add Contact
    [RelayCommand]
    async Task GoToAddContact()
    {
        await Application.Current.MainPage.Navigation
            .PushAsync(new AddContactPage());
    }
}