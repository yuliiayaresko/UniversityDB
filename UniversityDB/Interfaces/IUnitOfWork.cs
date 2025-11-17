using System.Data;

public interface IUnitOfWork : IDisposable
{
    IDbTransaction Transaction { get; }

    IStudentRepository Students { get; }
    IEnrollmentRepository Enrollments { get; }

    IProfessorRepository Professors { get; }
    IFacultyRepository Faculties { get; }
    IDepartmentRepository Departments { get; }
    IProgramRepository Programs { get; }
    ICourseRepository Courses { get; }
    ISectionRepository Sections { get; }

    void SaveChanges();
    void Rollback();
}