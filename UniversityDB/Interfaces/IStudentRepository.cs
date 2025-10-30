using System.Collections.Generic;

public interface IStudentRepository
{
    
    IEnumerable<ActiveStudentDto> GetActiveStudents();

    
    int CreateStudent(StudentCreationDto student);

    
    void SoftDeleteUser(int userId, int adminId);
}