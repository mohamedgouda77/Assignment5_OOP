using Assignment5_OOP.Q2_Interfaces;
using Assignment5_OOP.Q2_NameEnum;
using Assignment5_OOP.Q2_RoleEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Assignment5_OOP.Q2_Classes
{
    internal class AuthenticationService : IAuthenticationService
    {
        public bool? AuthenticateUser()
        { 
            Name ename = new Name();
            object name;
            Console.WriteLine("Enter Your Name");
            bool isbarsed;
            do
            {
                isbarsed = Enum.TryParse(typeof(Name), Console.ReadLine(), true, out name);
                if (!isbarsed)
                {
                    Console.WriteLine("Not Accepted Enter Name Again");
                }

            }
            while (!isbarsed);
            Console.WriteLine("Enter Password ");
            int.TryParse(Console.ReadLine(), out int pass);
            
            if (isbarsed==true)
            {
                
                Console.WriteLine("Accepted");
                Console.WriteLine($"Your Name is {name}");
                Console.WriteLine($"Your Password Is {pass}");
               
            }

         return null;
        }




        Role role=new Role();
        object Ro;
        public bool? AuthorizeUser()
        {
            Console.WriteLine("Enter Your Role");
            bool isbarsed2;
            
            do
            {
                isbarsed2 = Enum.TryParse(typeof(Role), Console.ReadLine(), true, out Ro);
                if (!isbarsed2)
                { 
                    Console.WriteLine("Invalid Role Enter role Again");
                }

            }
            while (!isbarsed2);

            if(isbarsed2 == true)
            {
                Console.WriteLine("Accepted");
                Console.WriteLine($"Your Role Is {Ro}");
            }

         return null;

        }
    }
}
