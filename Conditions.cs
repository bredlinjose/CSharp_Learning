namespace Practice {
    public class Conditions {
        public static void IfElseCondition(){
            int number = 15;

            if (number < 10) {
                Console.WriteLine("The number is less than 10.");
            }
            else if (number >= 10 && number <= 20) {
                Console.WriteLine("The number is between 10 and 20.");
            }
            else {
                Console.WriteLine("The number is greater than 20.");
            }
        }

        public static void SwitchCondition() {
            int day = 5;
            switch(day){
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid day of the week");
                    break;

            }
        }
    }
}