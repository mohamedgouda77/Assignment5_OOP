using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5_OOP.Q2_Interfaces
{
    public interface  IAuthenticationService
    {
        public bool? AuthenticateUser();
        public bool? AuthorizeUser();



    }
}
