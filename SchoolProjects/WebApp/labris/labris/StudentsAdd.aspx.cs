using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace labris
{
    public partial class StudentsAdd : System.Web.UI.Page
    {
        SchoolEntities2 db = new SchoolEntities2();

        protected void dvStudent_ItemInserting(object sender, DetailsViewInsertEventArgs e)
        {
            var student = new Student
            {
                FirstName = e.Values["FirstName"].ToString(),
                LastName = e.Values["LastName"].ToString(),
                EnrollmentDate = DateTime.Parse(e.Values["EnrollmentDate"].ToString())
            };

            db.Student.Add(student);
            db.SaveChanges();
            Response.Redirect("Students.aspx"); // после добавления возвращаемся к списку
        }
    }
}