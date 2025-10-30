using Dapper;
using System.Data;
using System.Collections.Generic;

public class SqlStudentRepository : IStudentRepository
{
    
    private readonly IUnitOfWork _uow; 
    private readonly IDbConnection _connection; 
   
    public SqlStudentRepository(IUnitOfWork uow) 
    {
        _uow = uow;
        _connection = uow.Transaction.Connection; 
    }
    
    public IEnumerable<ActiveStudentDto> GetActiveStudents()
    {
        return _connection.Query<ActiveStudentDto>(
            "SELECT * FROM v_ActiveStudents",
            transaction: _uow.Transaction 
        );
    }

    public int CreateStudent(StudentCreationDto student)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Login", student.Login);
        parameters.Add("@PasswordHash", student.PasswordHash);
        parameters.Add("@FirstName", student.FirstName);
        parameters.Add("@LastName", student.LastName);
        parameters.Add("@Email", student.Email);
        parameters.Add("@DateOfBirth", student.DateOfBirth);
        parameters.Add("@ProgramID", student.ProgramID);

        return _connection.QuerySingle<int>(
            "sp_CreateStudent",
            parameters,
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction 
        );
    }

    public void SoftDeleteUser(int userId, int adminId)
    {
        _connection.Execute(
            "sp_SoftDeleteUser",
            new { UserIDToDelete = userId, AdminUserID = adminId },
            commandType: CommandType.StoredProcedure,
            transaction: _uow.Transaction 
        );
    }
}