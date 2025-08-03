namespace OOPs_basicTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog d1=new Dog("Tommy", 5, "Labrador");
            d1.speak();
            d1.Bark();
            Cat c1 = new Cat("Kitty", 3);
            c1.speak();
            c1.Meow();
        }
    }
    class Animal
    {
        public string name;
        public int age;
        public Animal(string n, int a)
        {
            this.name = n;
            this.age = a;
        }
        public void speak()
        {
            Console.WriteLine($"Name:{name},age:{age}");
        }
    }
    class Dog : Animal
    {    
       
        string breed;
        public Dog(String n,int a,string b) : base(n,a)
        {
            this.breed = b;
        }
        public void Bark()
        {
            Console.WriteLine($"{breed} barks");
        }
    }
    class Cat : Animal
    {
        public Cat(string n,int a) :base(n,a)
        {

        }
        public void Meow()
        {
            Console.WriteLine("Meow...............");
        }
    }
}
