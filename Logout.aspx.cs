using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
                Session.Abandon();

                lblMessage.Text = "You have been successfully logged out.";

            }
        }
    }
}