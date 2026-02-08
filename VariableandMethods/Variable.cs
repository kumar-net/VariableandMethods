using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VariableandMethods
{
    internal class Variable
    {
        /*if you decalre any variable inside the method we called those variables as "local variables".
            //local variable liftime and accessbility is within the method only.
            //below int m1,m2,m3 variables are created inside the method.so these variables we called local variables*/

        /*method is used to perform some oprtion on the variables and return the data.
        if don't want return the data from the main method.you can go with void.
        void method just exceute the logic it.void doen't return any value from the method.*/
        //        Method syantax:
        //accessmodifier retruntype methodname(datatype variablename,....)
        //{
        //statments
        //}

        public int mul(int a, int b)
        {//int return type method will return int value
            int c = a * b;
            return c;
        }
    }
}
