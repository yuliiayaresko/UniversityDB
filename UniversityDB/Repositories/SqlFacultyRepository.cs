using Dapper;
using System.Data;

public class SqlFacultyRepository : IFacultyRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlFacultyRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateFaculty(string name)
    {
        return _connection.QuerySingle<int>(
            "sp_CreateFaculty",
            new { FacultyName = name },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}