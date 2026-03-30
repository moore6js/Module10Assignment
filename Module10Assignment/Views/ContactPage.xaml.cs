using Module10Assignment.Models.ViewModels;

namespace Module10Assignment.Views;

public partial class ContactPage : ContentPage
{
	private ContactsListViewModel contactViewModel;
    public ContactPage()
	{
		InitializeComponent();
		contactViewModel = new ContactsListViewModel();
		BindingContext = contactViewModel;
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		var contactList = new ContactsListPage();
		contactList.BindingContext = contactViewModel;
		Navigation.PushAsync(contactList);
    }
}