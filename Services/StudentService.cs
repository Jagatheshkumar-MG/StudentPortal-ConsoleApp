using System;
using System.Linq;
using System.Collections.Generic;
using MyApplication.Models;

namespace MyApplication.Services
{
    class StudentService
    {
        // ================= STORAGE =================

        Dictionary<int, Student> students = new Dictionary<int, Student>();
        Dictionary<int, Course> courses = new Dictionary<int, Course>();
        Dictionary<int, CourseBranch> branches = new Dictionary<int, CourseBranch>();
        Dictionary<int, Enrollment> enrollments = new Dictionary<int, Enrollment>();
        Dictionary<int, Academic> academics = new Dictionary<int, Academic>();
        Dictionary<(int EnrollmentId, int SubjectId), Mark> marks = new Dictionary<(int EnrollmentId, int SubjectId), Mark>();
        Dictionary<int, Subject> subjects = new();



        // ================= STUDENT =================

        public void AddStudent(Student student)
        {
            // if (students.ContainsKey(student.StudentId))
            // {
            //     Console.WriteLine("Student already exists.");
            //     return;
            // }

            // students.Add(student.StudentId, student);
            // Console.WriteLine("Student added successfully.");

            if (student.StudentId <= 0)
            {
                Console.WriteLine("Student ID must be greater than 0.");
                return;
            }

            if (students.ContainsKey(student.StudentId))
            {
                Console.WriteLine("Student already exists.");
                return;
            }

            if (string.IsNullOrWhiteSpace(student.Name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            if (student.Gender != "0" && student.Gender != "1")
            {
                Console.WriteLine("Invalid gender selection.");
                Console.WriteLine("0 = Male, 1 = Female");
                return;
            }

            student.Gender = student.Gender == "0" ? "Male" : "Female";

            if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains("@"))
            {
                Console.WriteLine("Invalid email format.");
                return;
            }

            if (string.IsNullOrWhiteSpace(student.Mobile) ||
                student.Mobile.Length != 10 ||
                !student.Mobile.All(char.IsDigit))
            {
                Console.WriteLine("Mobile number must be exactly 10 digits.");
                return;
            }

            if (string.IsNullOrWhiteSpace(student.RegistrationNo))
            {
                Console.WriteLine("Registration number cannot be empty.");
                return;
            }

           
            if (student.TypeOfAdmission != "0" && student.TypeOfAdmission != "1")
            {
                Console.WriteLine("Invalid admission type.");
                Console.WriteLine("0 = Counselling, 1 = Management");
                return;
            }

            student.TypeOfAdmission = student.TypeOfAdmission == "0" ? "Counselling" : "Management";

            
            students.Add(student.StudentId, student);
            Console.WriteLine("Student added successfully.");
        }

        public Student GetStudent(int studentId)
        {
            if (!students.ContainsKey(studentId))
            {
                return null;
            }

            return students[studentId];
        }

        public void DeleteStudent(int studentId)
        {
            if (!students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            students.Remove(studentId);
            Console.WriteLine("Student deleted successfully.");
        }


        // ================= COURSE =================

        public void AddCourse(Course course)
        {
            if (courses.ContainsKey(course.CourseId))
            {
                Console.WriteLine("Course already exists.");
                return;
            }

            courses.Add(course.CourseId, course);
            Console.WriteLine("Course added successfully.");
        }


        // ================= BRANCH =================

        public void AddBranch(CourseBranch branch)
        {
            if (branches.ContainsKey(branch.BranchId))
            {
                Console.WriteLine("Branch already exists.");
                return;
            }

            if (!courses.ContainsKey(branch.CourseId))
            {
                Console.WriteLine("Course does not exist.");
                return;
            }

            branches.Add(branch.BranchId, branch);
            Console.WriteLine("Branch added successfully.");
        }


        // ================= ENROLLMENT =================

        public void AddEnrollment(Enrollment enrollment)
        {
            if (enrollments.ContainsKey(enrollment.EnrollmentId))
            {
                Console.WriteLine("Enrollment already exists.");
                return;
            }

            if (!students.ContainsKey(enrollment.StudentId))
            {
                Console.WriteLine("Student does not exist.");
                return;
            }

            if (!courses.ContainsKey(enrollment.CourseId))
            {
                Console.WriteLine("Course does not exist.");
                return;
            }

            if (!branches.ContainsKey(enrollment.BranchId))
            {
                Console.WriteLine("Branch does not exist.");
                return;
            }

            enrollments.Add(enrollment.EnrollmentId, enrollment);
            Console.WriteLine("Enrollment added successfully.");
        }

        public Dictionary<int, Enrollment> GetEnrollmentsByStudent(int studentId)
        {
            Dictionary<int, Enrollment> result = new Dictionary<int, Enrollment>();

            foreach (KeyValuePair<int, Enrollment> entry in enrollments)
            {
                Enrollment e = entry.Value;

                if (e.StudentId == studentId)
                {
                    result.Add(entry.Key, e);
                }
            }

            return result;
        }



        // ================= ACADEMIC =================

        public void AddAcademic(Academic academic)
        {
            if (academics.ContainsKey(academic.AcademicId))
            {
                Console.WriteLine("Academic record already exists.");
                return;
            }

            if (!enrollments.ContainsKey(academic.EnrollmentId))
            {
                Console.WriteLine("Enrollment does not exist.");
                return;
            }

            academics.Add(academic.AcademicId, academic);
            Console.WriteLine("Academic details added.");
        }

        public Dictionary<int, Academic> GetAcademicsByStudent(int studentId)
        {
            Dictionary<int, Academic> result = new Dictionary<int, Academic>();

            foreach (KeyValuePair<int, Academic> entry in academics)
            {
                Academic a = entry.Value;

                if (enrollments[a.EnrollmentId].StudentId == studentId)
                {
                    result.Add(entry.Key, a);
                }
            }

            return result;
        }

        // ================= SUBJECTS =================

        public void AddSubject(Subject subject)
        {
            if (subjects.ContainsKey(subject.SubjectId))
            {
                Console.WriteLine("Subject already exists.");
                return;
            }

            subjects.Add(subject.SubjectId, subject);
            Console.WriteLine("Subject added successfully.");
        }




        // ================= MARKS =================

        public void AddMark(Mark mark)
        {
            var key = (mark.EnrollmentId, mark.SubjectId);

            // Key (Tuple) 	Value
            // (101, 5)	    Mark

            // Check enrollment exists
            if (!enrollments.ContainsKey(mark.EnrollmentId))
            {
                Console.WriteLine("Enrollment does not exist.");
                return;
            }

            // Check subject exists
            if (!subjects.ContainsKey(mark.SubjectId))
            {
                Console.WriteLine("Subject does not exist.");
                return;
            }

            if (marks.ContainsKey(key))
            {
                Console.WriteLine("Marks already entered for this subject.");
                return;
            }

            marks.Add(key, mark);
            Console.WriteLine("Marks added successfully.");
        }


        public Dictionary<(int EnrollmentId, int SubjectId), Mark> GetMarksByStudent(int studentId)
        {
            Dictionary<(int EnrollmentId, int SubjectId), Mark> result = new Dictionary<(int EnrollmentId, int SubjectId), Mark>();

            foreach (KeyValuePair<(int EnrollmentId, int SubjectId), Mark> entry in marks)
            {
                Mark m = entry.Value;

                if (enrollments[m.EnrollmentId].StudentId == studentId)
                {
                    result.Add(entry.Key, m);
                }
            }

            return result;
        }

    }
}