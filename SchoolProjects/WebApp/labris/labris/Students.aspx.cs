using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace labris
{
    public partial class Students : System.Web.UI.Page
    {
        SchoolEntities2 db = new SchoolEntities2();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            gvStudents.DataSource = db.Student.ToList();
            gvStudents.DataBind();
        }

        protected void btnAddStudent_Click(object sender, EventArgs e)
        {
            var s = new Student
            {
                FirstName = "Новый",
                LastName = "Студент",
                EnrollmentDate = DateTime.Now
            };
            db.Student.Add(s);
            db.SaveChanges();
            BindGrid();
        }

        protected void gvStudents_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvStudents_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = (int)gvStudents.DataKeys[e.RowIndex].Value;
            var student = db.Student.Find(id);
            if (student != null)
            {
                // Находим TextBox внутри текущей строки
                TextBox txtFirstName = (TextBox)gvStudents.Rows[e.RowIndex].FindControl("txtFirstName");
                TextBox txtLastName = (TextBox)gvStudents.Rows[e.RowIndex].FindControl("txtLastName");

                student.FirstName = txtFirstName.Text;
                student.LastName = txtLastName.Text;

                db.SaveChanges();
            }

            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = (int)gvStudents.DataKeys[e.RowIndex].Value;
            var student = db.Student.Find(id);
            if (student != null)
            {
                db.Student.Remove(student);
                db.SaveChanges();
            }
            BindGrid();
        }
    }
}
