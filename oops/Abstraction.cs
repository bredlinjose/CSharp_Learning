// Abstract class
abstract class PetAnimal
{
  // Abstract method (does not have a body)
  public abstract void animalSound();
  // Regular method
  public void sleep()
  {
    Console.WriteLine("Zzz");
  }
}

// Derived class (inherit from Animal)
class Cat : PetAnimal
{
  public override void animalSound()
  {
    // The body of animalSound() is provided here
    Console.WriteLine("The cat says: meow meow");
  }
}