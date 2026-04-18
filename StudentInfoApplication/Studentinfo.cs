using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




    public class StudentInfo
    {
        // Encapsulation: Private instance variables
        private string studentID;
        private string firstName;
        private string lastName;

        // Overloaded Constructor 1: Default
        public StudentInfo()
        {
            this.studentID = "N/A";
            this.firstName = "N/A";
            this.lastName = "N/A";
        }

        // Overloaded Constructor 2: Parameterized
        public StudentInfo(string studentID, string firstName, string lastName)
        {
            this.studentID = studentID;
            this.firstName = firstName;
            this.lastName = lastName;
        }

        // Properties (get and set methods)
        public string StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }
    }

