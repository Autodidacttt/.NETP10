using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    // In-memory data store (registered as Singleton in Program.cs)
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students = new()
        {
            new Student { Id = 1, EnrollmentNo = "92420103001", Name = "Amit Patel",
                Email = "amit.patel@marwadiuniversity.ac.in", Department = "CE",
                Semester = 5, Cgpa = 8.45 },
            new Student { Id = 2, EnrollmentNo = "92420103002", Name = "Riya Shah",
                Email = "riya.shah@marwadiuniversity.ac.in", Department = "IT",
                Semester = 5, Cgpa = 9.10 },
            new Student { Id = 3, EnrollmentNo = "92420103005", Name = "Rishi Mahara",
                Email = "rishi.mahara@marwadiuniversity.ac.in", Department = "CE",
                Semester = 5, Cgpa = 8.90 }
        };

        private int _nextId = 4;
        private readonly object _lock = new();

        public IEnumerable<Student> GetAll(string? department)
        {
            var query = _students.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(s => s.Department.Equals(
                    department, StringComparison.OrdinalIgnoreCase));

            return query.OrderBy(s => s.Id).ToList();
        }

        public Student? GetById(int id) =>
            _students.FirstOrDefault(s => s.Id == id);

        public Student Add(Student student)
        {
            lock (_lock)
            {
                student.Id = _nextId++;
                _students.Add(student);
                return student;
            }
        }

        public bool Update(int id, Student student)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.EnrollmentNo = student.EnrollmentNo;
            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Department = student.Department;
            existing.Semester = student.Semester;
            existing.Cgpa = student.Cgpa;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            _students.Remove(existing);
            return true;
        }
    }
}
