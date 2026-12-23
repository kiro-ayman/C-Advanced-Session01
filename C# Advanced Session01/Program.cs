using C__Advanced_Session01.constrains_classes;

namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            // generic class : allow you to write class and datatype is specified when you create an instance of the class
            // we use generics because it allows us to create a class that can work with any data type providing type safety and reusability.
            #endregion



            #region Q2
            //container class contain get and add
            Container<int> intContainer = new Container<int>();
            Container<string> stringContainer = new Container<string>();
            #endregion

            #region Q3
            //multiple type parameters: mean you can pass 2 diffrent types in prammter like int and string 
            Pair<int, string> pair = new Pair<int, string>(1, "One");
            Pair<string, double> pair2 = new Pair<string, double>("Pi", 3.14);
            #endregion

            #region Q4
            // generic method : allow you to write method and datatype is specified when you pass prammter type 
            int x = 10;
            int y = 15;
            Swap.swap<int>(ref x, ref y);
            #endregion

            #region Q5
            int max = FindMax<int>(10, 20);
            //Console.WriteLine($"Max of 10 and 20 is: {max}");
            string maxString = FindMax<string>("apple", "bananaaa");
            //Console.WriteLine($"Max of 'apple' and 'bananaaa' is: {maxString}");
            #endregion

            #region Q6
            // generic interface : allowing different classes to implement the same interface with different data types.
            #endregion

            #region Q7
            // its constrain allow only value type must be struct type 
            Struct_constraint<int> structConstraint = new Struct_constraint<int>();
            //Struct_constraint<string> structConstraint2 = new Struct_constraint<string>(); /*error because string is a reference type */
            #endregion

            #region Q8
            // its constrain allow only refrence type must be class type 
            //Class_constraint<int> classConstraint = new Class_constraint<int>();  /*error because int is a value type */
            Class_constraint<string> ClassConstraint2 = new Class_constraint<string>();
            #endregion

            #region Q9
            // T must have prammterless constructor
            New_constraint<int> paramConstraint = new New_constraint<int>();
            New_constraint<Container<string>> paramConstraint2 = new New_constraint<Container<string>>();
            // New_constraint<Pair<int,int>> paramConstraint3 = new New_constraint<Pair<int ,int>>(); /*error bec dont contain prammterless*/
            #endregion

            #region Q10
            // T must implement this interface 
            Interface_constraint<int> interfaceConstraint = new Interface_constraint<int>();
            //Interface_constraint<Container<int>> interfaceConstraint2 = new Interface_constraint<Container<int>>();/*error bec container dont implment icomparble*/
            #endregion

            #region Q11
            // T must be from base class or it drived 
            Base_class_constraint<Container<int>> baseClassConstraint = new Base_class_constraint<Container<int>>();
            #endregion

            #region Q12
            //You can apply multiple constraints to a generic type parameter using where and separate constraints with commas
            Multiple_constraints<Container<int>> multipleConstraints = new Multiple_constraints<Container<int>>();
            #endregion

            #region Q13
            //returns the default value of a type T
            #endregion

            #region Q14
            SafeList<int> numbers = new SafeList<int>();
            Console.WriteLine(numbers.Get(5));  

            #endregion


        }






        #region Q5 find max metod
        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        #endregion

    }
}
