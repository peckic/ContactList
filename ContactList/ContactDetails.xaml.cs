namespace ContactList;

public partial class ContactDetails : ContentPage
{
	public ContactDetails(Contact contact)
	{
		InitializeComponent();


        

        Image.Source = contact.Photo;
        LblContactName.Text = $"Name: {contact.Name}";
        LblContactEmail.Text = $"Email: {contact.Email}";
        LblContactPhoneNumber.Text = $"Phone Number: {contact.PhoneNumber}";
        LblContactDescription.Text = $"Description: {contact.Description}";
    }


    async void OnBackToContacts(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
}