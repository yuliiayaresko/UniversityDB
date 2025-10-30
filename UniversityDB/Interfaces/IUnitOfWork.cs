using System;
using System.Data;


public interface IUnitOfWork : IDisposable
{
    IDbTransaction Transaction { get; }
    IStudentRepository Students { get; }
    IEnrollmentRepository Enrollments { get; }

    void SaveChanges(); // Це наш Commit
    void Rollback(); // Це наш Rollback
}