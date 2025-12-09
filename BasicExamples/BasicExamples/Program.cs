using System;
using System.Linq;
namespace BasicExamples
{
    class Program
    {
        void Main(string[] args)
        {

            // 'var' lets the compiler infer the variable's type automatically.
            // It makes the code cleaner while still keeping the type safety.

            // 'var', değişkenin tipini derleyicinin otomatik olarak belirlemesini sağlar.
            // Kodu temiz tutarken tip güvenliğini korur.

            VarExample();

            //||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||

            // 'if-else' is a control structure that lets the program make decisions
            // based on conditions and execute different code blocks accordingly.

            // 'if-else', programın koşullara göre karar vermesini sağlayan
            // ve duruma göre farklı kod bloklarını çalıştıran bir kontrol yapısıdır.

            IfElseExample();

            //||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||

            // 'switch-case' allows the program to choose different code paths
            // based on the value of a variable.
            //
            // 'switch-case', programın bir değişkenin değerine göre
            // farklı kod yollarını seçmesini sağlayan bir kontrol yapısıdır.

            // 'switch-case' allows choosing different code blocks based on a variable's value.
            // 'if-else' checks conditions one by one and runs the first matching block.
            //
            // 'switch-case', bir değişkenin değerine göre farklı kod bloklarının seçilmesini sağlar.
            // 'if-else', koşulları tek tek kontrol eder ve ilk doğru olan bloğu çalıştırır.

            SwitchCaseExample();

        }


        public void VarExample()
        {
            // 'var' lets the compiler infer the variable's type automatically.
            // It makes the code cleaner while still keeping the type safety.

            // 'var', değişkenin tipini derleyicinin otomatik olarak belirlemesini sağlar.
            // Kodu temiz tutarken tip güvenliğini korur.




            // Create an array of fruit names.
            // Meyve isimlerinden oluşan bir dizi oluşturuyoruz.
            string[] fruits = { "Apple", "Banana", "Peach", "Car " };

            // 2) Use a LINQ query to filter fruits starting with 'C'.
            // 2) LINQ sorgusu kullanılarak 'C' ile başlayan meyveler filtrelenir.
            var fruit = from f in fruits

                        where f[0] == 'C'
                        select f;

            // 3) Loop through the array and print each fruit.
            // 3) Dizi içindeki her meyve döngü ile ekrana yazdırılır.
            foreach (string f in fruits)
                Console.WriteLine(f);

        }
        public void IfElseExample()
        {
            // 1) Ask the user to press a key.
            // 1) Kullanıcıdan bir tuşa basmasını istiyoruz.
            Console.WriteLine("Press A Key");

            // 2) Read the key pressed by the user and convert it to a char.
            // 2) Kullanıcının bastığı tuşu okuyup char türüne çeviriyoruz.
            char ch = (char)Console.Read();


            // 3) Check if the character is an uppercase letter.
            // 3) Karakterin büyük harf olup olmadığını kontrol ediyoruz.
            if (Char.IsUpper(ch))
            {
                // 4) If uppercase, print message.
                
                Console.WriteLine("The charater is upper");
            }
            // 5) Check if the character is a lowercase letter.
            else if (Char.IsLower(ch))
            {
                Console.WriteLine("The charater is lower");
            }
            // 6) Check if the character is a digit (0-9).
            else if (Char.IsDigit(ch))
            {
                Console.WriteLine("The charater is digit");
            }
            // 7) If none of the above, it is some other character.
            else
            {
                Console.WriteLine("The charater is not gooooood :(");
            }
        }

        public void SwitchCaseExample()
        {
            // 1) Create a new Random object.
            // 1) Yeni bir Random nesnesi oluşturuyoruz.
            Random rnd = new Random();



            // 2) Generate a random integer between 1 and 3 (inclusive).
            // 2) 1 ile 3 (dahil) arasında rastgele bir tamsayı üretiyoruz.
            int CaseSwitch = rnd.Next(1, 4);

            // 3) Start the switch-case structure to choose code based on the random number.
            // 3) Rastgele sayıya göre kodu seçmek için switch-case yapısını başlatıyoruz.
            switch (CaseSwitch)
            {

                //you know the drill :)
                case 1:
                    Console.WriteLine("Case 111111");
                    break;
                case 2:
                case 3:
                    Console.WriteLine($"Case  {CaseSwitch}");
                    break;

                default:
                    Console.WriteLine($"Erroorrr{CaseSwitch}");

                    break;
            }

        }
    }
}
