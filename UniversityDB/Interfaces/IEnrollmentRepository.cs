public interface IEnrollmentRepository
{
   
    void EnrollStudentOnSection(int studentId, int sectionId);

    
    void SetStudentGrade(int studentId, int sectionId, decimal grade);

    
    int GetFreeSeats(int sectionId);
}