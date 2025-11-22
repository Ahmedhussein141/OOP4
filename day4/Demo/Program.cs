using Demo.Overloading;
using Demo.Overriding;

namespace Demo
{
    internal class Program
    {
        static int SumTwoNumbers(int x, int y)
        {
            return x + y;
        }

        static int SumThreeNumbers(int x, int y, int z)
        {
            return x + y + z;
        }
        static void Main(string[] args)
        {
            #region Overloading
            #region Method Overloading
            //int a = 10, b = 20;
            //int Result = SumNumbers(a, b);
            //Result = SumNumbers(10, 20, 30);
            //SumNumbers(1.2, 1.2);
            //SumNumbers(y: 2.1, x: 10);
            //Console.WriteLine(Result); // 60

            //Console.WriteLine(10);
            //Console.WriteLine(2.2);
            //Console.WriteLine("2.2");
            #endregion

            #region Operator Overloading
            //Complex C1 = new Complex() { Real = 10, Img = 5 };
            //Complex C2 = new Complex() { Real = 6, Img = 2 };
            //Complex? C3 = default; // NULL

            #region Binary Operator
            //C3 = C1 + C2; // Valid => after Operator Overloading
            //C3 = C1 - C2; // Valid => after Operator Overloading
            //Console.WriteLine(value: $"C1 = {C1}");
            //Console.WriteLine(value: $"C2 = {C2}");
            //Console.WriteLine(value: $"C3 = {C3}");
            #endregion

            #region Unary Operators
            //C3 = ++C1; // Invalid 
            //Console. WriteLine("After PreFix C3 = ++C1");
            //Console.WriteLine(value: $"C1 = {C1}");
            //Console.WriteLine(value: $"C2 = {C3}");

            //C3 = C1++; //Postfix
            //Console.WriteLine("After PreFix C3 = ++C1");
            //Console.WriteLine(value: $"C1 = {C1}");
            //Console.WriteLine(value: $"C2 = {C3}");
            #endregion

            #region Relational Operators
            //if (C1 > C2)
            //    Console.WriteLine(value: "C1 > C2");
            //else
            //    Console.WriteLine(value: "C1 < C2 ");
            #endregion
            #endregion

            #region Casting Operator Overloading
            //Complex C1 = new Complex() { Real = 10, Img = 5 };

            //int X = (int) C1; // (int) Casting Operator

            //string str = C1; // (string) Casting Operator
            //str = (string) C1; // Explicit Casting Operator
            //Console.WriteLine(str);
            #endregion

            #region UserDefined Casting Operator Overloading
            //User userObj = new User()

            //{
            //    Id = 10,
            //    FullName = "Ahmed Tarek",
            //    Email = "ahmedTarek@gmail.com",
            //    Password = "P@ssw0rd",
            //    SecurityStamp = Guid.NewGuid()
            //};

            //UserViewModel userViewModel = (UserViewModel)userObj; 
            #endregion
            #endregion

            #region Overriding
            #region Example 01
            //TypeA typeAObj = new TypeA(1);
            //typeAObj.A = 10;
            //typeAObj.MyFun01(); // This is MyFun01 From Base And I Am Base
            //typeAObj.MyFun02(); // This is MyFun02 From Base And TypeA : A = 10

            //TypeB typeBObj = new TypeB(1, 2);
            //typeBObj.A = 10;
            //typeBObj.B = 20;
            //typeBObj.MyFun01(); // Static Polymorphism [Compile-time] -> Calling Function Based On Reference Type
            //                    // This is MyFun01 From Dervied and I am Child

            //typeBObj.MyFun02(); // Dynamic Polymorphism [Run-time] -> Calling Function Based On Object Type
            //                    // This Is MyFun02 From Dervied TypeB : A = 10 , B = 20 
            #endregion

            #region Example 02
            //TypeA refBase = new TypeB(1,2);
            //// Binding : Reference From Base Refer To An Object From Child

            //refBase.A = 10;
            ////refBase.B = 20; // Invalid
            //refBase.MyFun01(); // Static Polymorphism - Static Binding - Early Binding
            //                   // Compilation Time
            //                   // This Is MyFun01 From Base => I am Base
            //                   // MyFun01() Method Non virtual , Overrided Using "New"
            //                   // Resolve At Compile Time Based on Reference Type

            //refBase.MyFun02(); // Dynamic Polymorphism - Dynamic Binding - Late Binding
            //                   // Runtime
            //                   // This is MyFun02 TypeB : A = 10 , B = 2
            //                   // MyFun02() Method Virtual

            #endregion
            #endregion
        }
    }
}
