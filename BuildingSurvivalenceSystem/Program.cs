namespace BuildingSurvivalenceSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            SecuritySurvivalanceHub securitySurvivalanceHub = new SecuritySurvivalanceHub();

            EmployeeNotify employeeNotify1 = new EmployeeNotify(new Employee
            {
                Id = 1,
                FirstName = "Bob",
                LastName = "Jones",
                JobTitle = "Development Manager"
            });
            EmployeeNotify employeeNotify2 = new EmployeeNotify(new Employee
            {
                Id = 2,
                FirstName = "Dave",
                LastName = "Kendal",
                JobTitle = "Chief Information Officer"
            });


            SecurityNotify securityNotify = new SecurityNotify();

            employeeNotify1.Subscribe(securitySurvivalanceHub);
            employeeNotify2.Subscribe(securitySurvivalanceHub);
            securityNotify.Subscribe(securitySurvivalanceHub);

            securitySurvivalanceHub.ConfirmExternalVisitorEntersBuilding(1, "Andrew", "Jackson", "The Company", "Contractor", DateTime.Parse("12 May 2020 11:00"), 1);
            securitySurvivalanceHub.ConfirmExternalVisitorEntersBuilding(2, "Jane", "Davidson", "Another Company", "Lawyer", DateTime.Parse("12 May 2020 12:00"), 2);

            employeeNotify2.UnSubscribe();

            securitySurvivalanceHub.ConfirmExternalVisitorExitsBuilding(1, DateTime.Parse("12 May 2020 13:00"));
            securitySurvivalanceHub.ConfirmExternalVisitorExitsBuilding(2, DateTime.Parse("12 May 2020 15:00"));

            securitySurvivalanceHub.BuildingEntryCoutOffTimeReached();

            Console.ReadKey();

        }
    }

    public class Employee : IEmployee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string JobTitle{ get; set; }
    }

    public interface IEmployee
    {
        int Id { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string JobTitle { get; set; }
    }

    public abstract class Observer : IObserver<ExternalVisitor>
    {
        IDisposable cancellation;
        protected List<ExternalVisitor> externalVisitors = new List<ExternalVisitor>();

        public abstract void OnCompleted();

        public abstract void OnError(Exception error);

        public abstract void OnNext(ExternalVisitor value);

        public void Subscribe(IObservable<ExternalVisitor> provider)
        {
            cancellation = provider.Subscribe(this);
        }

        public void UnSubscribe()
        {
            cancellation.Dispose();
            externalVisitors.Clear();
        }

    }

    public class EmployeeNotify : Observer
    {
        IEmployee employee = null;
        
        public EmployeeNotify(IEmployee employee)
        {
            this.employee = employee;
        }

        public override void OnCompleted()
        {
            string heading = $"{employee.FirstName} {employee.LastName} Daily Visitor's Report";
            Console.WriteLine();

            Console.WriteLine(heading);
            Console.WriteLine(new string('-', heading.Length));
            Console.WriteLine();

            foreach (var externalVisitor in externalVisitors)
            {
                externalVisitor.InBuilding = false;
                Console.WriteLine($"{externalVisitor.Id,-6}{externalVisitor.FirstName,-15}{externalVisitor.LastName,-15}{externalVisitor.EntryDateTime.ToString("dd MMM yyyy hh:mm:ss"),-25}{externalVisitor.ExitDateTime.ToString("dd MMM yyyy hh:mm:ss tt"),-25}");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        public override void OnError(Exception error)
        {
            throw new NotImplementedException();
        }

        public override void OnNext(ExternalVisitor value)
        {
            var externalVisitor = value;

            if (externalVisitor.EmployeeContactId == employee.Id)
            {
                var externalVisitorListItem = externalVisitors.FirstOrDefault(e => e.Id == externalVisitor.Id);

                if (externalVisitorListItem == null)
                {
                    externalVisitors.Add(externalVisitor);
    
                    OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Employee);
                    Console.WriteLine($"{employee.FirstName} {employee.LastName} your visitor has arrived. Visitor Id({externalVisitor.Id}), FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), entered the building, DateTime({externalVisitor.EntryDateTime.ToString("dd MMM yyyy hh:mm:ss tt")})");
                    OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Normal);

                    Console.WriteLine();
                }
                else
                {
                    if (externalVisitor.InBuilding == false)
                    {
                        externalVisitorListItem.InBuilding = false;
                        externalVisitorListItem.ExitDateTime = externalVisitor.ExitDateTime;
                    }
                }
            }
        }

    }

    public class SecurityNotify : Observer
    {
        public override void OnCompleted()
        {
            string heading = $"Security Daily Visitor's Report";
            Console.WriteLine();

            Console.WriteLine(heading);
            Console.WriteLine(new string('-', heading.Length));
            Console.WriteLine();

            foreach (var externalVisitor in externalVisitors)
            {
                externalVisitor.InBuilding = false;
                Console.WriteLine($"{externalVisitor.Id,-6}{externalVisitor.FirstName,-15}{externalVisitor.LastName,-15}{externalVisitor.EntryDateTime.ToString("dd MMM yyyy hh:mm:ss"),-25}{externalVisitor.ExitDateTime.ToString("dd MMM yyyy hh:mm:ss tt"),-25}");
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        public override void OnError(Exception error)
        {
            throw new NotImplementedException();
        }

        public override void OnNext(ExternalVisitor value)
        {
            var externalVisitor = value;

            var externalVisitorListItem = externalVisitors.FirstOrDefault(e => e.Id == externalVisitor.Id);

            if(externalVisitorListItem == null)
            {
                externalVisitors.Add(externalVisitor);

                OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Security);
                Console.WriteLine($"Security notification: Visitor Id({externalVisitor.Id}), FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), entered the building, DateTime({externalVisitor.EntryDateTime.ToString("dd MMM yyyy hh:mm:ss tt")})");
                OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Normal);

            }
            else
            {
                if(externalVisitor.InBuilding == false)
                {
                    externalVisitorListItem.InBuilding = false;
                    externalVisitorListItem.ExitDateTime = externalVisitor.ExitDateTime;

                    
                    Console.WriteLine($"Security notification: Visitor Id({externalVisitor.Id}), FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), exited the building, DateTime({externalVisitor.ExitDateTime.ToString("dd MMM yyyy hh:mm:ss tt")})");
                    Console.WriteLine();
                }
            }
        }
    }

    public class UnSubscriber<ExternalVisitor> : IDisposable
    {
        List<IObserver<ExternalVisitor>> observers;
        IObserver<ExternalVisitor> observer;
        public UnSubscriber(List<IObserver<ExternalVisitor>> observers, IObserver<ExternalVisitor> observer)
        {
            this.observers = observers;
            this.observer = observer;
        }
        public void Dispose()
        {
            if (observers.Contains(observer))
                observers.Remove(observer);
        }
    }

    public class SecuritySurvivalanceHub : IObservable<ExternalVisitor>
    {
        private List<ExternalVisitor> externalVisitors;
        private List<IObserver<ExternalVisitor>> observers;

        public SecuritySurvivalanceHub()
        {
            externalVisitors = new List<ExternalVisitor>();
            observers = new List<IObserver<ExternalVisitor>>();
        }

        IDisposable IObservable<ExternalVisitor>.Subscribe(IObserver<ExternalVisitor> observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }

            foreach (var externalVisitor in externalVisitors)
                observer.OnNext(externalVisitor);

            return new UnSubscriber<ExternalVisitor>(observers, observer);
        }

        public void ConfirmExternalVisitorEntersBuilding(int id, string firstName, string lastName, string companyName, string jobTitle, DateTime entryDateTime, int employeeContactId)
        {
            ExternalVisitor externalVisitor = new ExternalVisitor
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                CompanyName = companyName,
                JobTitle = jobTitle,
                EntryDateTime = entryDateTime,
                InBuilding = true,
                EmployeeContactId = employeeContactId
            };

            externalVisitors.Add(externalVisitor);

            foreach (var observer in observers)
            {
                observer.OnNext(externalVisitor);
            }
        }

        public void ConfirmExternalVisitorExitsBuilding(int externalVisitorId, DateTime exitDateTime)
        {
            var externalVisitor = externalVisitors.FirstOrDefault(e => e.Id == externalVisitorId);

            if (externalVisitor != null)
            {
                externalVisitor.ExitDateTime = exitDateTime;
                externalVisitor.InBuilding = false;

                foreach (var observer in observers)
                {
                    observer.OnNext(externalVisitor);
                }
            }
        }
        
        public void BuildingEntryCoutOffTimeReached()
        {
            if(externalVisitors.Where(e => e.InBuilding == true).ToList().Count == 0)
            {
                foreach(var observer in observers)
                {
                    observer.OnCompleted();
                }
            }
        }
    }

    public class ExternalVisitor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public DateTime EntryDateTime { get; set; }
        public DateTime ExitDateTime { get; set; }
        public bool InBuilding { get; set; }
        public int EmployeeContactId { get; set; }
    }
 
    public static class OutputFormatter
    {
        public enum TextOutputTheme
        {
            Security,
            Employee,
            Normal
        }

        public static void ChangeOutputTheme(TextOutputTheme textOutputTheme)
        {
            if (textOutputTheme == TextOutputTheme.Employee)
            {
                Console.BackgroundColor = ConsoleColor.DarkMagenta;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (textOutputTheme == TextOutputTheme.Security)
            {
                Console.BackgroundColor = ConsoleColor.DarkBlue;
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else
            {
                Console.ResetColor();
            }
        }
    }

}


namespace GenericBubbleSort
{
    class Program
    {
        public static void Main(string[] args)
        {
            //object[] arr = new object[] {2,1,4,3};

            Employee[] arr = new Employee[] {
                new Employee{Id = 1, Name = "John" },
                new Employee{Id = 2, Name = "Bob" },
                new Employee{Id = 3, Name = "Greg" },
                new Employee{Id = 4, Name = "Tom" },
            };

            SortArray<Employee> sortArray = new SortArray<Employee>();

            sortArray.BubbleSort(arr);

            foreach (var obj in arr)
            {
                Console.WriteLine(obj);
            }

            Console.ReadKey();
        }
    }

    public class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CompareTo(Employee? obj)
        {
            return this.Id.CompareTo(obj.Id);
        }

        public override string ToString()
        {
            return $"{Id} {Name}";
        }
    }

    public class SortArray<T> where T : IComparable<T>
    {
        public void BubbleSort(T[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (arr[j].CompareTo(arr[j + 1]) > 0)
                    {
                        Swap(arr, j);
                    }
        }

        private void Swap(T[] arr, int i)
        {
            T temp = arr[i];
            arr[i] = arr[i + 1];
            arr[i + 1] = temp;
        }
    }
}