using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_doctordatadisplay
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating objects
            Doctor d = new Doctor();
            d.GetDoctorDetails();
            d.DisplayDoctorDetails();
            Console.ReadLine();
        }
    }
}
/* output

Enter doctor Id
12
Enter doctor name
sachin
Enter doctor age
55
Enter doctor Fee
500
Enter doctor address
hyderabad
Doctor ID is 12
Doctor Name sachin
Doctor Fees 500
Doctor Age 55
Doctor Doctor Address hyderabad
*/
