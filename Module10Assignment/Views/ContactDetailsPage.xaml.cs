namespace Module10Assignment.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage()
    {
        InitializeComponent();
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}