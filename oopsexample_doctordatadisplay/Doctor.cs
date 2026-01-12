using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_doctordatadisplay
{
    internal class Doctor
    {
        public int doctorFee, doctorId, doctorAge;
        string doctorName, doctorAddress;//instance variables
        public void GetDoctorDetails()
        {//whatever reading the data from command prompt we are assiging to above instance variables
            Console.WriteLine("Enter doctor Id");
            doctorId = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter doctor name");
            doctorName = Console.ReadLine();//deafult command prompt data is string format.due to that no need to parse the value
            Console.WriteLine("Enter doctor age");
            doctorAge = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter doctor Fee");
            doctorFee = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter doctor address");
            doctorAddress = Console.ReadLine();
        }
        public void DisplayDoctorDetails()
        {//we are printing the values of  doctor variables
            Console.WriteLine("Doctor ID is " + doctorId);
            Console.WriteLine("Doctor Name " + doctorName);
            Console.WriteLine("Doctor Fees " + doctorFee);
            Console.WriteLine("Doctor Age " + doctorAge);
            Console.WriteLine("Doctor Doctor Address " + doctorAddress);
        }
    }
}
