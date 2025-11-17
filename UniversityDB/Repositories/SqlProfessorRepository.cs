using Dapper;
using System.Data;

public class SqlProfessorRepository : IProfessorRepository
{
    private readonly IUnitOfWork _uow;
    private readonly IDbConnection _connection;

    public SqlProfessorRepository(IUnitOfWork uow)
    {
        _uow = uow;
        _connection = uow.Transaction.Connection;
    }

    public int CreateProfessor(ProfessorCreationDto professor)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Login", professor.Login);
        parameters.Add("@PasswordHash", professor.PasswordHash);
        parameters.Add("@FirstName", professor.FirstName);
        parameters.Add("@LastName", professor.LastName);
        parameters.Add("@Email", professor.Email);
        parameters.Add("@DepartmentID", professor.DepartmentID);

        return _connection.QuerySingle<int>(
            "sp_CreateProfessor",
            parameters,
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction
        );
    }
}