





Student student = new Student(13, "Mates");
student.Greet();
ChangeStudent(student);
student.Greet();

void ChangeStudent(Student s)
{
    s.name = "Nothing";
}
