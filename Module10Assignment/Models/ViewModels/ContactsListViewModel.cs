using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Module10Assignment.Models;

namespace Module10Assignment.Models.ViewModels
{
    public partial class ContactsListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Contact> contacts = new();

        [ObservableProperty]
        private Contact contact = new();

        [RelayCommand]
        private void Add()
        {
            Contacts.Add(Contact);
            Contact = new Contact();
        }
    }
}