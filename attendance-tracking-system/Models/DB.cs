using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace attendance_tracking_system.Models;

#nullable disable warnings

public class DB(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } // Student and Lecturer
    public DbSet<Lecturer> Lecturers { get; set; }
    public DbSet<Student> Students { get; set; }
    
    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseEnrolment> CourseEnrolments { get; set; }
    public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    public DbSet<ScheduledClass> ScheduledClasses { get; set; }
    public DbSet<Semester> Semesters { get; set; }
    public DbSet<LeaveApplication> LeaveApplications { get; set; }

}

public class User
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public string AccountStatus { get; set; }   // "Active", "Inactive", "Suspended"
    public string Role => GetType().Name;       // "Student" or "Lecturer"
}

public class Lecturer : User
{
    //  public string Department { get; set; }

    // Navigation properties
    public List<ScheduledClass> ScheduledClasses { get; set; } = [];
}

public class Student : User
{
    //  public string Major { get; set; }             if u wanna add "Programme" then u can create the table and add the attribute here

    // Navigation properties
    public List<CourseEnrolment> CourseEnrolments { get; set; } = [];
    public List<LeaveApplication> LeaveApplications { get; set; } = [];
}

public class Course
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string CourseId { get; set; }
    public string CourseCode { get; set; }
    public string CourseName { get; set; }
    public int CreditHours { get; set; }

    // Navigation properties
    public List<ScheduledClass> ScheduledClasses { get; set; } = [];
    public List<CourseEnrolment> CourseEnrolments { get; set; } = [];
}

public class CourseEnrolment
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string CourseEnrolmentId { get; set; }
    public double CurrentAttendancePercentage { get; set; }
    public double MinAttendancePercentage { get; set; } = 80.0; // Default minimum attendance percentage
    public DateTime EnrolmentDate { get; set; }
    public string Status { get; set; } // "Active", "Completed", "Dropped", "Resit", "Retake"

    // FK
    public string StudentId { get; set; }
    public string CourseId { get; set; }

    // Navigation properties
    public Student Student { get; set; }
    public Course Course { get; set; }
    public List<AttendanceRecord> AttendanceRecords { get; set; } = [];
}

public class AttendanceRecord
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string AttendanceRecordId { get; set; }
    public DateTime CheckInTime { get; set; }
    public string status { get; set; } // "Present", "Absent", "Late", "Leave"

    // FK
    public string CourseEnrolmentId { get; set; }
    public string ScheduledClassId { get; set; }
    // Navigation properties
    public ScheduledClass ScheduledClass { get; set; }
    public CourseEnrolment CourseEnrolment { get; set; }
}

public class ScheduledClass
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string ScheduledClassId { get; set; }
    public string Venue { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string AttendanceCode { get; set; }

    // FK
    public string CourseId { get; set; }
    public string LecturerId { get; set; }
    public string SemesterId { get; set; }

    // Navigation properties
    public Course Course { get; set; }
    public Lecturer Lecturer { get; set; }
    public Semester Semester { get; set; }
    public List<AttendanceRecord> AttendanceRecords { get; set; } = [];
}

public class Semester
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string SemesterId { get; set; }
    public string Session { get; set; } // e.g., "202305", "202601"
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } // "Active", "Inactive", "Completed"         not sure if we need this attribute or not

    // Navigation properties
    public List<ScheduledClass> ScheduledClasses { get; set; } = [];
}

public class LeaveApplication
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string LeaveApplicationId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; }
    public string AttachmentURL { get; set; }
    public DateTime AppliedDate { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string ApprovedBy { get; set; }
    public string Status { get; set; } // "Pending", "Approved", "Rejected"

    // FK
    public string StudentId { get; set; }

    // Navigation properties
    public Student Student { get; set; }
}
