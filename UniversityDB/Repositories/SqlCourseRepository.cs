using Dapper;
using System.Data;

public class SqlCourseRepository : ICourseRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlCourseRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateCourse(string name, int credits, int programId)
    {
        return _connection.QuerySingle<int>(
            "sp_CreateCourse",
            new { CourseName = name, Credits = credits, ProgramID = programId },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}