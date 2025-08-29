using System;

namespace Demo
{

    public delegate int StringFuncDelegate(string str);
    // new delegate [Class]
    // ref From Delegate Can Refer to Functions or More [ pointer ] Functions

    internal class Program
    {

        static void Main(string[] args)
        {
            #region EX 01 
            ////int X = StringFunctions.GetCountOfUpperCaseChar(); //invalid

            //// 1. Declare Reference From Delegate
            //StringFuncDelegate stringFunc;
            ////stringFunc = new StringFuncDelegate(StringFunctions.GetCountOfUpperCaseChar);

            ////2. Initialize Reference From Delegate[Pointer To Function]
            //Func<string , int>  fanc= StringFunctions.GetCountOfUpperCaseChar;
            //int Result = fanc("RouTe");
            //Console.WriteLine(Result);
            //stringFunc = StringFunctions.GetCountOfLowerCaseChar;

            ////3. Use Delegate Reference [Call Method] 

            //int result = stringFunc.Invoke("RouTe");
            //int result2 = stringFunc("Nouri Aldrissi"); //same as above line
            //Console.WriteLine(result2);
            //Console.WriteLine(result);
            #endregion

            #region EX2
            //int[] Numbers = { 7, 5, 6, 3, 2, 1, 8, 9, 4, 3 };


            //Func<int,int,bool> sortingTypes = SortingTypes.SortAsc;

            //SortingAlgorihms<int>.BubbleSort(Numbers, sortingTypes);

            //foreach (int i in Numbers)
            //    Console.WriteLine(i);

            //string[] Names = { "Omar", "nouri", "Amr", "Salma"};
            //SortingAlgorihms<string,string,bool>.BubbleSort(Names, SortingTypes.SortAsc);
            //foreach (string name in Names)
            //    Console.WriteLine(name);

            #endregion

            #region EX3

            //List<int> Numbers = Enumerable.Range(1, 100).ToList();

            //List<int> OddNumbers = FilterLists.FindElements(Numbers, FilterOfList.CheckOdd);
            //List<int> EvenNumbers = FilterLists.FindElements(Numbers, FilterOfList.CheckEven);
            //List<int> Divisable07Numbers = FilterLists.FindElements(Numbers, FilterOfList.Divisible7);

            //foreach (int num in Divisable07Numbers)
            //    Console.Write($"{num} ");


            //List<string> names = new List<string>() { "Omar", "nouri", "Amr", "Salma", "Ali", "Sami", "Lama" };
            //List<string> ShortNames = FilterLists.FindElements(names, FilterOfList.CheckLengthMoreThanFour);
            //foreach (string name in ShortNames)
            //    Console.WriteLine(name);

            #endregion

            #region Built in Delegate 


            #region Action<T>

            //Action action = TestBuiltinDelegate.Print;
            //action.Invoke();
            //action();

            //Action<string> action2 = TestBuiltinDelegate.Print;
            //action2.Invoke("Nouri");
            //action2("Aldrrisi");
            //Console.WriteLine();

            #endregion


            #region Func<T, TResult>

            //Func<int, string> func = TestBuiltinDelegate.Casting;
            //string str = func.Invoke(42);
            //str = func(200);
            //Console.WriteLine(str);

            #endregion

            #region Predicate<T>

            //Predicate<int> predicate = TestBuiltinDelegate.CheckPostive;
            //bool flag = predicate.Invoke(10);
            //flag = predicate(20);
            //Console.WriteLine(flag);


            #endregion

            #endregion

            #region Anonymous Method

            #region Action<T>

            //Action action = delegate () { Console.WriteLine("Hello From Action Delegate"); };
            //action.Invoke();
            //action();

            //Action<string> action2 = delegate (string name) { Console.WriteLine($"Hello {name}"); };
            //action2.Invoke("Nouri");
            //action2("Aldrrisi");
            //Console.WriteLine();

            #endregion


            #region Func<T, TResult>

            //Func<int, string> func = delegate (int num) { return num.ToString(); };
            //string str = func.Invoke(42);
            //str = func(200);
            //Console.WriteLine(str);

            #endregion

            #region Predicate<T>

            //Predicate<int> predicate = delegate (int num) { return num > 0; };
            //bool flag = predicate.Invoke(10);
            //flag = predicate(20);
            //Console.WriteLine(flag);

            #endregion


            #endregion


            #region Lambda Expression



            #region Action<T>

            //Action action =  () => { Console.WriteLine("Hello From Action Delegate"); };
            //action.Invoke();
            //action();

            //Action<string> action2 = (name) => { Console.WriteLine($"Hello {name}"); };
            //action2.Invoke("Nouri");
            //action2("Aldrrisi");
            //Console.WriteLine();

            #endregion


            #region Func<T, TResult>

            //Func<int, string> func = num => num.ToString();
            //string str = func.Invoke(42);
            //str = func(200);
            //Console.WriteLine(str);

            #endregion

            #region Predicate<T>

            //Predicate<int> predicate = num =>  num > 0;
            //bool flag = predicate.Invoke(10);
            //flag = predicate(20);
            //Console.WriteLine(flag);

            #endregion


            #endregion


            #region List<T>Methods Take Function As Parameter :
            //List<int> Numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

            ////bool falg = Numbers.Exists( Number => Number == 10 );
            //int falg = Numbers.Find( X => X % 2 == 0);
            //int FindLast = Numbers.FindLast(X => X % 2 == 0);
            //int Index = Numbers.FindIndex(X => X % 2 == 0);
            //List<int> Numberss = Numbers.FindAll(X => X % 2 == 0);
            //foreach (int i in Numberss)
            //    Console.WriteLine(i);

            //Numbers.ForEach(X => Console.WriteLine(++X));
            //bool falg = Numbers.TrueForAll(X => X % 2 == 0);
            //Console.WriteLine(falg);

            //Numbers.RemoveAll(X => X % 2 == 0);
            //foreach (int i in Numbers)
            //    Console.WriteLine(i);

            #endregion

            #region Functional Programming Paradigm 

            //Action action = FunctionalRetutnDelegate.DelegateAction();
            //action();

            //bool flag = Check(10);
            //Console.WriteLine(flag);
            //FunctionalRetutnDelegate.DelegateAction().Invoke();
            //FunctionalRetutnDelegate.DelegateAction()();


            // Predicate<int> predicate = FunctionalRetutnDelegate.DelegatePredicate();
            //flag = predicate(20);
            //Console.WriteLine(flag);

            //FunctionalRetutnDelegate.DelegatePredicate().Invoke(30);


            FunctionalRetutnDelegate.DelegateFunc().Invoke([ 'N', 'o', 'u', 'r', 'i' ]);
            string str = FunctionalRetutnDelegate.DelegateFunc().Invoke(new char[] { 'A', 'l', 'd', 'r', 'i', 's', 's', 'i' });
            Console.WriteLine(str);
            #endregion
        }

        public static bool Check(int num) => num == 10;
    }
}
