using System;
using System.Collections.Generic;

namespace LazyLoading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee();
            Console.WriteLine(e.EmployeeName);

            foreach (Projects oi in e.Projects)
            {
                Console.WriteLine(oi.ProjectsNumber);
            }

            Console.ReadLine(); // optional, better for console
        }
    }

    public class Employee
    {
        public string EmployeeName { get; set; } = "John Doe";

        private List<Projects> _projects = null;

        public List<Projects> Projects
        {
            get
            {
                if (_projects == null)
                {
                    // Simulate loading projects from a database or external source
                    _projects = LoadProjects();
                }
                return _projects;
            }
        }

        private List<Projects> LoadProjects()
        {
            // Simulated data retrieval
            return new List<Projects>
            {
                new Projects { ProjectsNumber = "P1" },
                new Projects { ProjectsNumber = "P2" },
                new Projects { ProjectsNumber = "P3" }
            };
        }
    }

    public class Projects
    {
        public string ProjectsNumber { get; set; }
    }
}
