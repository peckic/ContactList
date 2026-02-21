namespace ContactList
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ContactDetails), typeof(ContactDetails));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
