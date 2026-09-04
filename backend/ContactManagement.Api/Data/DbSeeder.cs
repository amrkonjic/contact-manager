using ContactManagement.Api.Models;

namespace ContactManagement.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Contacts.Any())
        {
            return;
        }

        var workTag = new Tag
        {
            Name = "Work"
        };

        var friendTag = new Tag
        {
            Name = "Friend"
        };

        var supplierTag = new Tag
        {
            Name = "Supplier"
        };

        var contacts = new List<Contact>
        {
            new Contact
            {
                FirstName = "Ivan",
                LastName = "Horvat",
                Street = "Ilica 10",
                City = "Zagreb",
                PostalCode = "10000",
                Country = "Croatia",
                Description = "Backend developer and colleague.",

                PhoneNumbers =
                {
                    new PhoneNumber
                    {
                        Type = "Mobile",
                        Value = "+385 91 123 4567"
                    },
                    new PhoneNumber
                    {
                        Type = "Work",
                        Value = "+385 1 1234 567"
                    }
                },

                Emails =
                {
                    new Email
                    {
                        Type = "Work",
                        Value = "ivan.horvat@example.com"
                    },
                    new Email
                    {
                        Type = "Private",
                        Value = "ivan.horvat.private@example.com"
                    }
                },

                ContactTags =
                {
                    new ContactTag
                    {
                        Tag = workTag
                    },
                    new ContactTag
                    {
                        Tag = friendTag
                    }
                }
            },

            new Contact
            {
                FirstName = "Ana",
                LastName = "Kovač",
                Street = "Vukovarska 25",
                City = "Zagreb",
                PostalCode = "10000",
                Country = "Croatia",
                Description = "Friend from university.",

                PhoneNumbers =
                {
                    new PhoneNumber
                    {
                        Type = "Mobile",
                        Value = "+385 98 234 5678"
                    }
                },

                Emails =
                {
                    new Email
                    {
                        Type = "Private",
                        Value = "ana.kovac@example.com"
                    }
                },

                ContactTags =
                {
                    new ContactTag
                    {
                        Tag = friendTag
                    }
                }
            },

            new Contact
            {
                FirstName = "Marko",
                LastName = "Babić",
                Street = "Industrijska 5",
                City = "Split",
                PostalCode = "21000",
                Country = "Croatia",
                Description = "Business supplier.",

                PhoneNumbers =
                {
                    new PhoneNumber
                    {
                        Type = "Work",
                        Value = "+385 21 345 678"
                    }
                },

                Emails =
                {
                    new Email
                    {
                        Type = "Work",
                        Value = "marko.babic@example.com"
                    }
                },

                ContactTags =
                {
                    new ContactTag
                    {
                        Tag = workTag
                    },
                    new ContactTag
                    {
                        Tag = supplierTag
                    }
                }
            }
        };

        context.Contacts.AddRange(contacts);

        context.SaveChanges();
    }
}