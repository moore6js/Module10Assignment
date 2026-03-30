using CommunityToolkit.Mvvm.ComponentModel;
using Module10Assignment.Models;


namespace Module10Assignment.Models.ViewModels
{
    public partial class ContactDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private Contact contact;
    }
}