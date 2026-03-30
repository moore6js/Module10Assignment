using System.Linq;
using Module10Assignment.Models.ViewModels;
using Module10Assignment.Models;

namespace Module10Assignment.Views;

public partial class ContactsListPage : ContentPage
{
    public ContactsListPage()
    {
        InitializeComponent();
    }

    private async void Cv_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var contact = e.CurrentSelection.FirstOrDefault() as Models.Contact;
        if (contact == null)
            return;

        var contactViewModel = new ContactDetailsViewModel { Contact = contact };
        var contactDetail = new ContactDetailsPage();
        contactDetail.BindingContext = contactViewModel;

        await Navigation.PushAsync(contactDetail);
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}