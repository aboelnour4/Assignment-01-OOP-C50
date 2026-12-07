using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_01_OOP_C50
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
            //-------------------------------------------------------------------------------------------------------------
            //Struct is value type 
            //modifying the copied variabel dont affect the original variable .
            //--------------------------------------------------------------------------------------------------------------
            //b)  What happens when a Customer variable is copied into another variable and one variable modifies the object

            // class is refrance type 
            // tow variables refer to the same object modifying the object through one variable affect the other variable



            #endregion

            #region Q2
            // a) Identify at least three problems with this design from an encapsulation perspective.
            //-----------------------------------------------------
            //  1- all fields are public so anyone can access and modify them 

            //  2- There is no data validation to prevent invalid values

            //  3- The design dont provide data protection because the internal data is exposed
            //----------------------------------------
            // b) How can private fields and public properties improve this design?
            //----------------------------------------
            // private fields protect the data from direct access while public properties provide controlled access to read and modify the data
            // properties can also contain validation to prevent invalid values and improve encapsulation
            #endregion










    }
    }
    }
