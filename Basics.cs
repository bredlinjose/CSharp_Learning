class Basics {
    public static void Concatination(){
        int age = 28;
        Console.WriteLine("My age is " + age);
        Console.WriteLine($"My age is {age}");
        Console.WriteLine(string.Concat("My age is ", age));
    }

    public static void VariablesDataTypeAndTypeCasting() {
        int rollNum = 1234567890;
        long phoneNum = 8526003286L;
        float height = 178.12345678F;
        double weight = 67.123456789D;
        string name = "Bredlin";
        char initial = 'T';
        int digit = 'T';
        Console.WriteLine(digit);
        Console.WriteLine((int) weight);
        Console.WriteLine((int) height);

        int myInt = 10;
        double myDouble = 5.25;
        bool myBool = true;

        Console.WriteLine(Convert.ToString(myInt));    // convert int to string
        Console.WriteLine(Convert.ToDouble(myInt));    // convert int to double
        Console.WriteLine(Convert.ToInt32(myDouble));  // convert double to int
        Console.WriteLine(Convert.ToString(myBool));   // convert bool to string

        Console.WriteLine("Roll Number: " + rollNum);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Initial: " + initial);
        Console.WriteLine("Weight: " + weight);
        Console.WriteLine("Height: " + height);
        Console.WriteLine("Phone Number" + phoneNum);    
    }
}