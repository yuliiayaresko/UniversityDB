using Microsoft.Data.SqlClient;
using System.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnection _connection;
    private IDbTransaction _transaction;
    private bool _disposed;

    // Існуючі
    public IStudentRepository Students { get; private set; }
    public IEnrollmentRepository Enrollments { get; private set; }

    // НОВІ
    public IProfessorRepository Professors { get; private set; }
    public IFacultyRepository Faculties { get; private set; }
    public IDepartmentRepository Departments { get; private set; }
    public IProgramRepository Programs { get; private set; }
    public ICourseRepository Courses { get; private set; }
    public ISectionRepository Sections { get; private set; }

    public IDbTransaction Transaction => _transaction;

    public UnitOfWork(string connectionString)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction();

        // Ініціалізуємо усі репозиторії
        Students = new SqlStudentRepository(this);
        Enrollments = new SqlEnrollmentRepository(this);

        // НОВІ
        Professors = new SqlProfessorRepository(this);
        Faculties = new SqlFacultyRepository(this);
        Departments = new SqlDepartmentRepository(this);
        Programs = new SqlProgramRepository(this);
        Courses = new SqlCourseRepository(this);
        Sections = new SqlSectionRepository(this);
    }

    public void SaveChanges()
    {
        try
        {
            _transaction.Commit();
        }
        catch
        {
            _transaction.Rollback();
            throw;
        }
        finally
        {
            _transaction.Dispose();
            _transaction = _connection.BeginTransaction();
        }
    }

    public void Rollback()
    {
        try
        {
            _transaction.Rollback();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = _connection.BeginTransaction();
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            if (_transaction != null)
            {
                // Rollback any uncommitted changes
                try
                {
                    _transaction.Rollback();
                }
                catch { /* Log rollback failure */ }

                _transaction.Dispose();
            }
            if (_connection != null)
            {
                _connection.Dispose();
            }
            _disposed = true;
        }
    }
}