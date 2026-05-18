using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtectedAM
{
    //====================WITHOUT CONSTRUCTOR========================================================
    //class Myclass
    //{
    /*
     * PROTECTED ACCESS MODIFIER==>IF WE DECLARE A CLASS OR CLASS MEMBER
     * ACCESS MODIFIERS AS PROTECTED WHICH CAN BE ACCESSED  
     * IN CURRENT CLASS AND AS WELL AS IN DERIVED CLASS
   */
    //    protected int a;

    //    public void Method()
    //    {
    //        Console.WriteLine("value of a is:" + a);
    //    }

    //}
    //class NewClass : Myclass
    //{
    //    public void Method2()
    //    {
    //        Console.WriteLine("Value of a is:" + a);
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        NewClass obj = new NewClass();
    //        obj.Method();
    //        obj.Method2();
    //    }
    //}
    //==================WITHCONSTRUCTOR==============================================
    //class Myclass
    //{
    //    protected int a;

    //    public void Method()
    //    {
    //        Console.WriteLine("value of a is:" + a);
    //    }

    //}
    //class NewClass:Myclass
    //{
    //    public NewClass(int aa)
    //    {
    //        a = aa;
    //    }
    //    public void Method2()
    //    {
    //        Console.WriteLine("Value of a is:" + a);
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        NewClass obj =new NewClass(100);
    //        obj.Method();
    //        obj.Method2();
    //    }
    //}

    //=============================================================================================================================================
    //class Myclass
    //{
    //    protected int a;

    //    public void Method()
    //    {
    //        Console.WriteLine("value of a is:" + a);
    //    }

    //}
    //class NewClass : Myclass
    //{
    //    //==========PARAMETERIZED CONSTRUCTOR******FOR THIS we have to pass the values  in object creation constructor call [NewClass(100)]
    //    //public NewClass(int aa)
    //    //{
    //    //    a = aa;
    //    //}
    //    //================PARAMETERLESS CONSTRUCTOR==================
    //    public NewClass()
    //    {
    //        a = 10;
    //    }
    //    public void Method2()
    //    {
    //        Console.WriteLine("Value of a is:" + a);
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        //NewClass obj=new NewClass(100); //for parameterized constructor
    //        NewClass obj = new NewClass();//for parameterless constructor...
    //        obj.Method();
    //        obj.Method2();
    //    }
    //}


    //==================================================================================================

   //class Student
   // {
   //     protected Student(int id)
   //     {
   //         Console.WriteLine("Protected constructor is called:" + id);
   //     }
   // }
   // class Student1:Student
   // {
   //     public Student1(int id):base(id)
   //     {
   //         Console.WriteLine("Derived class constructor will be called:"+id);
   //     }
   // }
   // internal class program
   // {
   //     static void Main(string[] args)
   //     {
   //         Student1 std = new Student1(100);
   //     }
   // }

    //===================================================================================================================
}