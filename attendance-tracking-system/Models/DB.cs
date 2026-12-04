using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace attendance_tracking_system.Models;

#nullable disable warnings

public class DB(DbContextOptions options) : DbContext(options)
{

}

