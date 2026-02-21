using ContactList;
using System.Collections.ObjectModel;

namespace ContactList
{
    public partial class MainPage : ContentPage
    {

        public List<ContactGroup> Contacts = new List<ContactGroup>();

        public MainPage()
        {
            InitializeComponent();

            Contacts.Add(new ContactGroup("A", new List<Contact> {
        new Contact(){ Name="Apple",Photo="pictwo.png",Email="apple.martin@email.com",PhoneNumber="(555) 102-3847",Description="Marketing coordinator who enjoys hiking and photography on weekends."},
        new Contact(){ Name="Alex",Photo="picone.png",Email="alex.jordan@email.com",PhoneNumber="(555) 214-9831",Description="Software developer passionate about mobile apps and game design."},
        new Contact(){ Name="Annise",Photo="picfour.png",Email="annise.clark@email.com",PhoneNumber="(555) 378-5520",Description="Graphic designer with a love for minimalist design and coffee."}
        }));
            Contacts.Add(new ContactGroup("B", new List<Contact> {
        new Contact(){ Name="Berry",Photo="pictwo.png",Email="berry.thomas@email.com",PhoneNumber="(555) 441-2298",Description="Fitness trainer who enjoys outdoor sports and healthy cooking."},
        new Contact(){ Name="Brayden",Photo="picthree.png",Email="brayden.smith@email.com",PhoneNumber="(555) 593-6674",Description="IT support specialist and part-time musician."},
        new Contact(){ Name="Bella",Photo="picfour.png",Email="bella.rivera@email.com",PhoneNumber="(555) 682-3109",Description="Elementary school teacher who loves reading and traveling."}
        }));
            Contacts.Add(new ContactGroup("C", new List<Contact> {
        new Contact(){ Name="Cherry",Photo="pictwo.png",Email="cherry.wilson@email.com",PhoneNumber="(555) 703-1184",Description="Event planner known for creative themes and organization skills."},
        new Contact(){ Name="Clara",Photo="picfour.png",Email="clara.evans@email.com",PhoneNumber="(555) 824-9921",Description="Accountant who enjoys solving complex financial problems."},
        new Contact(){ Name="Chaplin",Photo="pictwo.png",Email="chaplin.morris@email.com",PhoneNumber="(555) 931-4476",Description="Film enthusiast and freelance videographer."}
        }));
            Contacts.Add(new ContactGroup("D", new List<Contact> {
        new Contact(){ Name="Darren",Photo="picone.png",Email="darren.hughes@email.com",PhoneNumber="(555) 147-8862",Description="Project manager with strong leadership and communication skills."},
        new Contact(){ Name="Donner",Photo="picthree.png",Email="donner.brooks@email.com",PhoneNumber="(555) 258-7743",Description="Cybersecurity analyst focused on network protection."},
        new Contact(){ Name="Darling",Photo="pictwo.png",Email="darling.foster@email.com",PhoneNumber="(555) 369-5501",Description="Content writer who enjoys blogging about technology and travel."}
        }));
            Contacts.Add(new ContactGroup("E", new List<Contact> {
        new Contact(){ Name="Emmanuel",Photo="picone.png",Email="emmanuel.ross@email.com",PhoneNumber="(555) 480-6639",Description="Business analyst who enjoys data visualization and strategy planning."},
        new Contact(){ Name="Elsa",Photo="pictwo.png",Email="elsa.martinez@email.com",PhoneNumber="(555) 591-2247",Description="Nurse with a passion for community health outreach."},
        new Contact(){ Name="Elise",Photo="picfour.png",Email="elise.nguyen@email.com",PhoneNumber="(555) 602-9183",Description="UX designer focused on improving user experience and accessibility."}
        }));


            CVContacts.ItemsSource = Contacts;

            BindingContext = this;
        }

        private async void CVContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault() as Contact;
            if (selectedItem == null) return;
            Navigation.PushAsync(new ContactDetails(selectedItem));
            ((CollectionView)sender).SelectedItem = null;
        }




    }


   
}

