namespace RomanToInt;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(RomanToInt("III"));
        
        static int RomanToInt(string s) {
            int number = 0;
            char[] sc = s.ToCharArray();
            int oldNumber = 0;
            for(int i = s.Length-1;i >= 0;i--){
                int currentNumber = RomanCharToInt(sc[i]);
                if(currentNumber>=oldNumber) {
                    number += currentNumber;
                    oldNumber = currentNumber;
                }else {
                    number -= currentNumber;
                }
            }
            return number;
        }
        static int RomanCharToInt(char c) {
            switch(c) {
                case 'I': return 1;
                case 'V': return 5;
                case 'X': return 10;
                case 'L': return 50;
                case 'C': return 100;
                case 'D': return 500;
                case 'M': return 1000;
            }

            return 0;
        }
        
    }
}