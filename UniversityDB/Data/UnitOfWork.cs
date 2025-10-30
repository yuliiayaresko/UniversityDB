using Microsoft.Data.SqlClient;
using System.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnection _connection;
    private IDbTransaction _transaction;
    private bool _disposed;

    
    public IStudentRepository Students { get; private set; }
    public IEnrollmentRepository Enrollments { get; private set; }

    
    public IDbTransaction Transaction => _transaction;
   


    public UnitOfWork(string connectionString)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction(); 

       
        Students = new SqlStudentRepository(this);
        Enrollments = new SqlEnrollmentRepository(this);
        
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
        _transaction.Rollback();
        _transaction.Dispose();
        _transaction = _connection.BeginTransaction();
    }

    public void Dispose() 
    {
        if (!_disposed)
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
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