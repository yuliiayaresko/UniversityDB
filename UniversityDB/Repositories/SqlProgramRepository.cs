using Dapper;
using System.Data;

public class SqlProgramRepository : IProgramRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlProgramRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateProgram(string name, int departmentId)
    {
        return _connection.QuerySingle<int>(
            "sp_CreateProgram",
            new { ProgramName = name, DepartmentID = departmentId },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}