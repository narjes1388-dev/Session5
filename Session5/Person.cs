namespace Session5
{
    public class Person
    {
        //private Person()
        //{

        //}
        //public Person(string firstName, string lastName)
        //{

        //}
        //public Person(string ggg, string fff, int i = 0)
        //{

        //} 
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        public string GenderText
        {
            get
            {
                switch (Gender)
                {
                case Genders.Man:
                return "آقا";
                case Genders.Woman:
                return "خانم";
                default:
                return "نامشخص";
                }
            }
        }
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }

        protected void DisplayFullName()
        {
            System.Console.WriteLine(FullName);
        }
    }
}
