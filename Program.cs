using System;

namespace Practice
{
    class Trial
    {

        static void Main(string[] args)
        {

            // // Basics
            // Basics.Concatination();
            // Basics.VariablesDataTypeAndTypeCasting();

            // Loop.ForLoop();
            // Loop.WhileLoop();
            // Loop.ForEachLoop();

            // Conditions.IfElseCondition();
            // Conditions.SwitchCondition();

            // Console.WriteLine(Methods.Addition(45,68));
            // Console.WriteLine(Methods.Addition(45.98, 23.18));
            // Console.WriteLine(Methods.Addition(45, 67.23));
            // Console.WriteLine(Methods.Addition(45.17, 23));

            // Methods obj = new Methods();
            // obj.NonStaticMethod();

            // //Constructor
            // Car1 Ford = new Car1("Mustang", "Red", 1969);
            // Console.WriteLine(Ford.color + " " + Ford.year + " " + Ford.model);

            // // Inheritance
            // Car myCar = new Car();
            // myCar.honk();
            // Console.WriteLine(myCar.brand + " " + myCar.modelName);

            // // Encapsulation
            // Person myObj = new Person();
            // myObj.Name = "Liam";
            // Console.WriteLine(myObj.Name);

            // // Polymorphism
            // Animal myAnimal = new Animal();  // Create a Animal object
            // Animal myPig = new Pig();  // Create a Pig object
            // Animal myDog = new Dog();  // Create a Dog object

            // myAnimal.animalSound(); // The animal makes a sound
            // myPig.animalSound(); // The animal makes a sound
            // myDog.animalSound(); // The animal makes a sound

            //Pig pig = new Pig();
            //Dog dog = new Dog();
            //dog.animalSound(); // The dog says: bow wow
            //pig.animalSound(); // The pig says: wee wee

            // // Abstraction
            // Cat myCat = new Cat();
            // myCat.animalSound();
            // myCat.sleep();

            // // Interface
            // DemoClass myObj = new DemoClass();
            // myObj.myMethod();
            // myObj.myOtherMethod();

            //// Enum
            //Console.WriteLine((int)Months.February);


            // // Exception Handling
            // ExceptionHandling.TryCatchFinally();
            // ExceptionHandling.checkAge(15);
            // ExceptionHandling.checkAge(27);

            Console.WriteLine("Current Time: " + DateTime.Now.ToString("F"));
            Console.WriteLine("Current Time: " + DateTime.Now.ToString("HH:mm:ss"));

        }
    }

}
