using Microsoft.AspNetCore.Http.HttpResults;

List<Teacher> teachers = [
    new() { Name = "Micke", Subject = "Prog", Salary = 51000},
    new() { Name = "Martin", Subject = "Dig", Salary = 50000},
    new() { Name = "Christian", Subject = "Kemi", Salary = int.MaxValue},
];
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "HEJ då");

app.MapGet("/micke/", TestTeacher);

app.MapGet("/teacher/", ListTeachers);

app.MapGet("/teacher/{n}", GetTeacher);

app.MapPost("/teacher/", Addteacher);

app.Run();




IResult Addteacher(Teacher t)
{
    teachers.Add(t);
    return Results.Ok();
}


IResult GetTeacher(int n )
{
    if (n < 0 || n >= teachers.Count)
    {
        return Results.NotFound();
    }
    
    return Results.Ok(teachers[n]);
}


List<Teacher> ListTeachers()
{
    return teachers;
};



static Teacher TestTeacher()
{
    return new()
    {
        Name = "Micke",
        Subject = "Prog",
        Salary = 51000

    };
}