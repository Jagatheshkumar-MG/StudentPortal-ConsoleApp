using System;
using System.Collections.Generic;
using MyApplication.Models;
using MyApplication.Services;

namespace MyApplication
{
    class Program
    {
        static void Main()
        {
            StudentService service = new StudentService();

            while (true)
            {
                ClearScreen();
                PrintHeader("Student Portal");
                Console.WriteLine("1. Student Data");
                Console.WriteLine("2. Parent Data (Course / Branch / Subject)");
                Console.WriteLine("3. Enrollment");
                Console.WriteLine("4. Academic Data (Marks)");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");

                int choice;
                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (choice)
                {
                    // ================= STUDENT DATA =================
                    case 1:
                        PrintHeader("Student Data");
                        Console.WriteLine("1. Add Student");
                        Console.WriteLine("2. Search Student");
                        Console.WriteLine("3. Delete Student");
                        Console.WriteLine("4. Back");
                        Console.Write("Enter choice: ");

                        int sChoice = Convert.ToInt32(Console.ReadLine());
                        if (sChoice == 1) AddStudent(service);
                        else if (sChoice == 2) SearchStudent(service);
                        else if (sChoice == 3) DeleteStudent(service);
                        Pause();

                        break;
                        

                    // ================= PARENT DATA =================
                    case 2:
                        PrintHeader("Parent Data (Course / Branch / Subject)");
                        Console.WriteLine("1. Add Course");
                        Console.WriteLine("2. Add Branch");
                        Console.WriteLine("3. Add Subject");
                        Console.WriteLine("4. Back");
                        Console.Write("Enter choice: ");

                        int pChoice = Convert.ToInt32(Console.ReadLine());
                        if (pChoice == 1) AddCourse(service);
                        else if (pChoice == 2) AddBranch(service);
                        else if (pChoice == 3) AddSubject(service);
                        Pause();

                        break;

                    // ================= ENROLLMENT =================
                    case 3:
                        PrintHeader("Enrollment");
                        Console.WriteLine("1. Enroll Student");
                        Console.WriteLine("2. Back");
                        Console.Write("Enter choice: ");

                        int eChoice = Convert.ToInt32(Console.ReadLine());
                        if (eChoice == 1) EnrollStudent(service);
                        Pause();

                        break;

                    // ================= ACADEMIC DATA =================
                    case 4:
                        PrintHeader("Academic Data");
                        Console.WriteLine("1. Add Attendance");
                        Console.WriteLine("2. View Attendance");
                        Console.WriteLine("3. Add Marks");
                        Console.WriteLine("4. View Marks");
                        Console.WriteLine("5. Back");
                        Console.Write("Enter choice: ");

                        int aChoice = Convert.ToInt32(Console.ReadLine());
                        if (aChoice == 1) AddAttendance(service);
                        else if (aChoice == 2) ViewAttendance(service);
                        else if (aChoice == 3) AddMarks(service);
                        else if (aChoice == 4) ViewMarks(service);
                        Pause();

                        break;

                    case 5:
                        Console.WriteLine("Exiting...");
                        Console.WriteLine("Thank you for using Student Portal.");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }

        }

        static void ClearScreen()
        {
            Console.Clear();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("=======================================");
            Console.WriteLine($"        {title.ToUpper()}");
            Console.WriteLine("=======================================\n");
        }


        // ================= ADD STUDENT =================
        static void AddStudent(StudentService service)
        {
            try
            {
                Student s = new Student();

                int studentId;
                while (true)
                {
                    Console.Write("Student ID: ");
                    if (!int.TryParse(Console.ReadLine(), out studentId) || studentId <= 0)
                    {
                        Console.WriteLine("Student ID must be a number greater than 0.");
                        continue;
                    }
                    break;
                }
                s.StudentId = studentId;


                Console.Write("Name: ");
                s.Name = Console.ReadLine();

                while (true)
                {
                    Console.Write("Gender (0 = Male, 1 = Female): ");
                    string input = Console.ReadLine();

                    if (input == "0")
                    {
                        s.Gender = "Male";
                        break;
                    }
                    else if (input == "1")
                    {
                        s.Gender = "Female";
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Enter 0 or 1.");
                    }
                }


                Console.Write("Address: ");
                s.Address = Console.ReadLine();

                Console.Write("Email: ");
                s.Email = Console.ReadLine();

                Console.Write("Mobile: ");
                s.Mobile = Console.ReadLine();

                Console.Write("Registration No: ");
                s.RegistrationNo = Console.ReadLine();

                while (true)
                {
                    Console.Write("Type Of Admission (0 = Counselling, 1 = Management): ");
                    string input = Console.ReadLine();

                    if (input == "0")
                    {
                        s.TypeOfAdmission = "Counselling";
                        break;
                    }
                    else if (input == "1")
                    {
                        s.TypeOfAdmission = "Management";
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Enter 0 or 1.");
                    }
                }

                if (!ConfirmAction("Do you want to add this student"))
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }


                service.AddStudent(s);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= ADD COURSE =================
        static void AddCourse(StudentService service)
        {
            try
            {
                Course c = new Course();

                Console.Write("Course ID: ");
                c.CourseId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Course Name: ");
                c.CourseName = Console.ReadLine();

                service.AddCourse(c);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= ADD BRANCH =================
        static void AddBranch(StudentService service)
        {
            try
            {
                CourseBranch b = new CourseBranch();

                Console.Write("Branch ID: ");
                b.BranchId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Branch Name: ");
                b.BranchName = Console.ReadLine();

                Console.Write("Course ID: ");
                b.CourseId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Total Years: ");
                b.TotalYears = Convert.ToInt32(Console.ReadLine());

                Console.Write("Total Semesters: ");
                b.TotalSemesters = Convert.ToInt32(Console.ReadLine());

                service.AddBranch(b);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= ENROLL STUDENT =================
        static void EnrollStudent(StudentService service)
        {
            try
            {
                Enrollment e = new Enrollment();

                Console.Write("Enrollment ID: ");
                e.EnrollmentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Student ID: ");
                e.StudentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Course ID: ");
                e.CourseId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Branch ID: ");
                e.BranchId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Semester: ");
                e.SemesterId = Convert.ToInt32(Console.ReadLine());

                while (true)
                {
                    Console.Write("Shift (0 = Morning, 1 = Evening): ");
                    string input = Console.ReadLine();

                    if (input == "0")
                    {
                        e.Shift = "Morning";
                        break;
                    }
                    else if (input == "1")
                    {
                        e.Shift = "Evening";
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Enter 0 or 1.");
                    }
                }

                e.IsActive = true;
                e.EnrollmentDate = DateTime.Now;

                if (!ConfirmAction("Confirm enrollment for this student"))
                {
                    Console.WriteLine("Enrollment cancelled.");
                    return;
                }


                service.AddEnrollment(e);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= SEARCH STUDENT =================
        static void SearchStudent(StudentService service)
        {
            try
            {
                Console.Write("Enter Student ID: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                Student s = service.GetStudent(studentId);
                if (s == null)
                {
                    Console.WriteLine("Student not found.");
                    return;
                }

                Console.WriteLine("\n--- Student Details ---");
                Console.WriteLine("ID    : " + s.StudentId);
                Console.WriteLine("Name  : " + s.Name);
                Console.WriteLine("Email : " + s.Email);
                Console.WriteLine("Mobile: " + s.Mobile);

                Dictionary<int, Enrollment> enrollments =
                    service.GetEnrollmentsByStudent(studentId);

                if (enrollments.Count == 0)
                {
                    Console.WriteLine("No enrollments found.");
                    return;
                }

                Console.WriteLine("\n--- Enrollments ---");

                foreach (KeyValuePair<int, Enrollment> entry in enrollments)
                {
                    Enrollment e = entry.Value;

                    Console.WriteLine("Enrollment ID : " + e.EnrollmentId);
                    Console.WriteLine("Course ID     : " + e.CourseId);
                    Console.WriteLine("Branch ID     : " + e.BranchId);
                    Console.WriteLine("Semester      : " + e.SemesterId);
                    Console.WriteLine("Shift         : " + e.Shift);
                    Console.WriteLine("Active        : " + e.IsActive);
                    Console.WriteLine("----------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= DELETE STUDENT =================

        static void DeleteStudent(StudentService service)
        {
            try
            {
                Console.Write("Enter Student ID to delete: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Are you sure you want to delete this student? (y/n): ");
                string confirm = Console.ReadLine();

                if (confirm?.ToLower() != "y")
                {
                    Console.WriteLine("Delete cancelled.");
                    return;
                }

                service.DeleteStudent(studentId);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }


        // ================= ADD SUBJECT =================

        static void AddSubject(StudentService service)
        {
            try
            {
                Subject s = new Subject();

                Console.Write("Subject ID: ");
                s.SubjectId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Subject Name: ");
                s.SubjectName = Console.ReadLine();

                Console.Write("Course ID: ");
                s.CourseId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Branch ID: ");
                s.BranchId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Total Marks: ");
                s.TotalMarks = Convert.ToInt32(Console.ReadLine());

                service.AddSubject(s);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= ADD MARKS =================

        static void AddMarks(StudentService service)
        {
            try
            {
                Mark m = new Mark();

                Console.Write("Enrollment ID: ");
                m.EnrollmentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Subject ID: ");
                m.SubjectId = Convert.ToInt32(Console.ReadLine());

                int totalMarks;
                while (true)
                {
                    Console.Write("Total Marks: ");
                    if (int.TryParse(Console.ReadLine(), out totalMarks) && totalMarks > 0)
                    {
                        m.TotalMarks = totalMarks;
                        break;
                    }
                    Console.WriteLine("Total marks must be greater than 0.");
                }

                while (true)
                {
                    Console.Write("Marks Scored: ");
                    if (!int.TryParse(Console.ReadLine(), out int scored))
                    {
                        Console.WriteLine("Enter a valid number.");
                        continue;
                    }

                    if (scored < 0)
                    {
                        Console.WriteLine("Marks cannot be negative.");
                        continue;
                    }

                    if (scored > totalMarks)
                    {
                        Console.WriteLine("Marks scored cannot be greater than total marks.");
                        continue;
                    }

                    m.MarksScored = scored;
                    break;
                }

                if (!ConfirmAction("Do you want to add marks"))
                {
                    Console.WriteLine("Operation cancelled.");
                    return;
                }


                service.AddMark(m);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= VIEW MARKS =================

       static void ViewMarks(StudentService service)
        {
            try
            {
                Console.Write("Enter Student ID: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                Dictionary<(int EnrollmentId, int SubjectId), Mark> marks =
                    service.GetMarksByStudent(studentId);

                if (marks.Count == 0)
                {
                    Console.WriteLine("No marks found.");
                    return;
                }

                Console.WriteLine("\n--- Marks ---");
                foreach (KeyValuePair<(int EnrollmentId, int SubjectId), Mark> entry in marks)
                {
                    Mark m = entry.Value;

                    Console.WriteLine("Subject ID   : " + m.SubjectId);
                    Console.WriteLine("Marks Scored: " + m.MarksScored);
                    Console.WriteLine("---------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= ADD ACADEMIC =================

        static void AddAttendance(StudentService service)
        {
            try
            {
                Academic a = new Academic();

                Console.Write("Academic ID: ");
                a.AcademicId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enrollment ID: ");
                a.EnrollmentId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Semester: ");
                a.Semester = Convert.ToInt32(Console.ReadLine());

                while (true)
                {
                    Console.Write("Attendance (%): ");
                    if (!double.TryParse(Console.ReadLine(), out double att))
                    {
                        Console.WriteLine("Enter a valid number.");
                        continue;
                    }

                    if (att < 0 || att > 100)
                    {
                        Console.WriteLine("Attendance must be between 0 and 100.");
                        continue;
                    }

                    a.Attendance = att;
                    break;
                }

                service.AddAcademic(a);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ================= VIEW ACADEMIC =================

        static void ViewAttendance(StudentService service)
        {
            try
            {
                Console.Write("Enter Student ID: ");
                int studentId = Convert.ToInt32(Console.ReadLine());

                var academics = service.GetAcademicsByStudent(studentId);

                if (academics.Count == 0)
                {
                    Console.WriteLine("No academic records found.");
                    return;
                }

                Console.WriteLine("\n--- Attendance Records ---");

                foreach (var entry in academics)
                {
                    Academic a = entry.Value;

                    Console.WriteLine($"Enrollment ID : {a.EnrollmentId}");
                    Console.WriteLine($"Semester      : {a.Semester}");
                    Console.WriteLine($"Attendance    : {a.Attendance}%");
                    Console.WriteLine("--------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Confirmation
        static bool ConfirmAction(string message)
        {
            Console.Write($"{message} (Y/N): ");
            string input = Console.ReadLine()?.Trim().ToUpper();

            return input == "Y";
        }


    }
} 