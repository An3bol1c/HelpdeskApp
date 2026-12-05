using Microsoft.EntityFrameworkCore;

namespace HelpdeskApp.Models;

[Index(nameof(Page), IsUnique = true)]
public class PageView
{
    public int Id { get; set; }
    public string Page { get; set; } = "";
    public int Count { get; set; }
}