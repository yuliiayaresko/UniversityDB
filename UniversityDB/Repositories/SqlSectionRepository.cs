using Dapper;
using System.Data;

public class SqlSectionRepository : ISectionRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlSectionRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateSection(int courseId, int professorId, string semester, int year, int capacity)
    {
        return _connection.QuerySingle<int>(
            "sp_CreateSection",
            new
            {
                CourseID = courseId,
                ProfessorID = professorId,
                Semester = semester,
                Year = year,
                MaxCapacity = capacity
            },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}