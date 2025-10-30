// Цей клас просто передає параметри для sp_CreateStudent
public class StudentCreationDto
{
    public string Login { get; set; }
    public string PasswordHash { get; set; } // В реальному житті, ви б хешували пароль тут
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int ProgramID { get; set; }
}