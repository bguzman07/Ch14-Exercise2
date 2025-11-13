namespace CustomerMaintenance
{
    public class Customer
    {
        private string firstName = "";
        private string lastName = "";
        private string email = "";

        public Customer() { }

        public Customer(string firstName, string lastName, string email) =>
            (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

        public string FirstName 
        { 
            get => firstName; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of first name is 30 characters.");
                }
                firstName = value;
            } 
        }

        public string LastName 
        { 
            get => lastName; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of last name is 30 characters.");
                }
                lastName = value;
            }
        }

        public string Email 
        { 
            get => email; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of email address is 30 characters.");
                }
                email = value;
            }
        }

        public virtual string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
    }
    
    public class WholesaleCustomer : Customer
    {
        public string Company = null!;

        public WholesaleCustomer() { }

        public WholesaleCustomer(string firstName, string lastName, string email, string company)
        {
            base.FirstName = firstName;
            base.LastName = lastName;
            base.Email = email;
            this.Company = company;
        }

        public override string GetDisplayText() => $"{FirstName} {LastName}, {Email} ({Company})";
    }

    public class RetailCustomer : Customer
    {
        public string HomePhone = null!;

        public RetailCustomer() { }

        public RetailCustomer(string firstName, string lastName, string email, string homePhone)
        {
            base.FirstName = firstName;
            base.LastName = lastName;
            base.Email = email;
            this.HomePhone = homePhone;
        }

        public override string GetDisplayText() => $"{FirstName} {LastName}, {Email} ph: {HomePhone}";
    }
}
