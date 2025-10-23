using Microsoft.AspNetCore.Mvc.Rendering;
using StudentGradesApp.Models;

namespace StudentGradesApp.DTO
{
    public class StudentIndexViewModel
    {
        public List<Student> Students { get; set; }
        public string SearchQuery { get; set; }
        public string Filter { get; set; }
        public string SortField { get; set; }
        public string SortOrder { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public List<SelectListItem> FilterOptions { get; set; }
        public List<SelectListItem> PageSizeOptions { get; set; }

        // Total pages for pagination
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}
