using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction_Dynamic_Polymorphsim
{

    abstract class Animal
    {
        public abstract void Speak();

        public virtual void Info()
        {
            Console.WriteLine("This is an Animal class");
        }
    }

    class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Dog Barks");
        }

        public override void Info()
        {
            Console.WriteLine("This is a Dog class");
        }
    }

    class Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Meow");
        }

        public override void Info()
        {
            Console.WriteLine("This is a Cat class");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal d = new Dog();
            d.Speak();
            d.Info();

            Animal c = new Cat();
            c.Speak();
            c.Info();
        }
    }
}