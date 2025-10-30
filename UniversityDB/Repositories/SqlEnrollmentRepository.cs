using Dapper;
using System.Data;

public class SqlEnrollmentRepository : IEnrollmentRepository
{
   
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;
    
    public SqlEnrollmentRepository(IUnitOfWork uow) 
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }
    

    public void EnrollStudentOnSection(int studentId, int sectionId)
    {
        _connection.Execute(
            "sp_EnrollStudentInSection",
            new { StudentID = studentId, SectionID = sectionId },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction 
        );
    }

    public void SetStudentGrade(int studentId, int sectionId, decimal grade)
    {
        _connection.Execute(
            "sp_SetStudentGrade",
            new { StudentID = studentId, SectionID = sectionId, Grade = grade },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction 
        );
    }

    public int GetFreeSeats(int sectionId)
    {
        return _connection.QuerySingle<int>(
            "SELECT dbo.fn_GetSectionFreeSeats(@SectionID) AS FreeSeats",
            new { SectionID = sectionId },
            transaction: _uow.Transaction 
        );
    }
}