using System;

namespace MyApplication.Models
{
    class Enrollment
    {
        // Primary key
        public int EnrollmentId;

        // Foreign keys
        public int StudentId;
        public int CourseId;
        public int BranchId;
        public int SemesterId;

        // Admission details
        public string TypeOfAdmission;
        public string Shift; // Morning / Evening

        // Status
        public bool IsActive;

        // Metadata
        public DateTime EnrollmentDate;
    }
}