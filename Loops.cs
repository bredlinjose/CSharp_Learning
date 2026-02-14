namespace Practice{
    class Loop {
        public static void ForLoop(){
            string name = "Bredlin Jose";
            for(int i = 0;i<name.Length; i++) {
                if(name[i] != ' ') {
                    Console.Write("*");
                }else {
                    Console.Write(" ");
                }
            }
        }
    
        public static void WhileLoop(){
            Console.WriteLine("Enter the number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            int i = 2;
            while(i <= num) {
                Console.Write(i + " ");
                i+=2;
            }
        }

        public static void ForEachLoop(){
            string name = "Bredlin";
            foreach(char c in name){
                Console.WriteLine(c);
            }
        }
    
    
    }
}