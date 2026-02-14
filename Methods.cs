class Methods{
    public static int Addition(int a, int b){
        return a + b;
    }
    public static double Addition(double a, double b){
        return a + b;
    }
    public static double Addition(int a, double b){
        return a + b;
    }
    public static double Addition(double a, int b){
        return a + b;
    }

    public void NonStaticMethod() {
        Console.WriteLine("non static method");
    }
}