namespace ConsoleApp6
{
    class Phonebook
    {
        Dictionary<string , string> Friends;
        public Phonebook()
        {
            Friends = new Dictionary<string , string>();    
        }
        public void AddFriend(string Phone, string Fullname)
        {
            if (Friends.ContainsKey(Phone))
            {
                Console.WriteLine("Phone is definded   ");
            }
            else
            {
                Friends.Add(Phone, Fullname);
            }
        }
        public void searchFriendByName(string Name)
        {
            if (Friends.ContainsValue(Name))
            {
                foreach (var item in Friends)
                {
                    if (item.Value == Name)
                    {
                        Console.WriteLine(item.Key);
                    }
                }
            }
        }
        public void RemoveFriendByName(string Name)
        {
            if (Friends.ContainsValue(Name))
            {
                foreach (var item in Friends)
                {
                    if (item.Value == Name)
                    {
                        Friends.Remove(item.Key);
                    }
                }
            }
        }
        public void changePhoneNumber(string Phone, string newPhone)
        {
            if (Friends.ContainsKey(Phone))
            {
                string value = Friends[Phone];
                Friends.Remove(Phone);
                Friends.Add(newPhone, value);
            }
        }
        public void showAll()
        {
            foreach (var item in Friends)
            {
                Console.WriteLine($"Phone number : {item.Key} .Name: {item.Value}");
            }
        }    
    internal class Program
        {
            static void Main(string[] args)
            {
                Phonebook phonebook = new Phonebook();
                phonebook.AddFriend("0960181342", "Artem");
                phonebook.AddFriend("0933381342", "Alex");
                phonebook.AddFriend("0960187652", "Illya");
                phonebook.AddFriend("0960112342", "Olena");
                phonebook.AddFriend("0966458942", "Anton");
                phonebook.AddFriend("0961111112", "Stepan");
                phonebook.AddFriend("0966423442", "Vika");
                phonebook.AddFriend("0966423942", "Nastya");

                phonebook.showAll();

                Console.WriteLine("Search friend Alex");
                phonebook.searchFriendByName("Alex");

                Console.WriteLine("Search friend Olena");
                phonebook.searchFriendByName("Olena");


                Console.WriteLine("change number Artem");
                phonebook.changePhoneNumber("0960181342", "0937400383");
                phonebook.showAll();
            }
        }
    
    }
}
