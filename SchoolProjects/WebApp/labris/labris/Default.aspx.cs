using System;

namespace labris
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnStudents_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Students.aspx");
        }

        protected void btnCourses_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Courses.aspx");
        }
    }
}
