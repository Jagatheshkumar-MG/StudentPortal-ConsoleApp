namespace MyApplication.Models
{
    class CourseBranch
    {
        public int BranchId;
        public string BranchName;

        public int CourseId;      // FK → Course
        public int TotalYears;
        public int TotalSemesters;
    }
}