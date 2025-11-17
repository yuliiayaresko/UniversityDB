using Dapper;
using System.Data;

public class SqlDepartmentRepository : IDepartmentRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlDepartmentRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateDepartment(string name, int facultyId)
    {
        return _connection.QuerySingle<int>(
            "sp_CreateDepartment",
            new { DepartmentName = name, FacultyID = facultyId },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}