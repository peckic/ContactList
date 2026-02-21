using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactList
{
    public class ContactGroup : List<Contact>
    {
        public string Title { get; set; }

        public ContactGroup(string title, List<Contact> contacts) : base(contacts)
        {
            Title = title;
        }

    }
}
