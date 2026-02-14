class Person
{
  private string name; // field
  public string Name   // property
  {
    get { return name; }
    set { name = value; }
  }
}

// Short-hand

// class Person
// {
//   public string Name  // property
//   { get; set; }
// }