public interface ISectionRepository
{
    int CreateSection(int courseId, int professorId, string semester, int year, int capacity);
}