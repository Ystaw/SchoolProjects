using System;
using System.Linq;

namespace labris
{
    public partial class Courses : System.Web.UI.Page
    {
        // Новый DbContext
        SchoolEntities2 db = new SchoolEntities2();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Загружаем кафедры
                ddlDepartments.DataSource = db.Department.ToList();
                ddlDepartments.DataTextField = "Name";
                ddlDepartments.DataValueField = "DepartmentID";
                ddlDepartments.DataBind();

                ddlDepartments.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Выберите кафедру--", "0"));
            }
        }

        protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            int deptId = int.Parse(ddlDepartments.SelectedValue);
            if (deptId == 0)
            {
                gvCourses.DataSource = null;
            }
            else
            {
                gvCourses.DataSource = db.Course.Where(c => c.DepartmentID == deptId).ToList();
            }
            gvCourses.DataBind();
        }
    }
}
