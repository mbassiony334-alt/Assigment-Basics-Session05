namespace Assigment_Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Book b1=new Book();
            //b1.password-> cant acces the properiy because his Access Modifiers private just can use it in his origin class scope


            Console.WriteLine(b1.copiesInStock);// WILL PRINT BECAUSE THE CLASS BOOK IN SAME NAME space internal  can use it 

            b1.Title = "Data";
            Console.WriteLine(b1.Title);

            /*Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
                assign it Genre.Science, and print it */

            //b1.gn = genureEnum.NonFiction;
            b1.gn = (genureEnum)1;
            Console.WriteLine(b1.gn);
            Console.WriteLine(b1.gn.ToString());
            string genreText = "Science";
            b1.gn = Enum.Parse<genureEnum>(genreText);
            Console.WriteLine(b1.gn);

            /*Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
                    attempt the conversion. Print "Unknown genre" if it fails.*/

            genreText = "Mystery";
            bool enumisValid = Enum.TryParse<genureEnum>(genreText,out b1.gn) && Enum.IsDefined<genureEnum>(b1.gn);
            string message = enumisValid ? "not a valid Genre value" : "unknown ";
            Console.WriteLine(message);

        }
    }
}

