using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegisterClick(object sender, EventArgs e)
        {
             Response.Redirect("register.aspx");
        }

        protected void btnSignInClick(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}