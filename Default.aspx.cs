using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnShowAppStartTime_Click(object sender, EventArgs e)
        {
            lblShowStartTime.Text = "Application Started at:" + Application["AppStartTime"]; 
        }

        protected void btnRegisterClick(object sender, EventArgs e)
        {
           
        }

        protected void btnSignInClick(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }

        protected void btnMemberClick(object sender, EventArgs e)
        {
            Response.Redirect("member.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("staff.aspx");
        }

        protected void btnCookieTryIt_Click(object sender, EventArgs e)
        {
            Response.Redirect("CookieTryIt.aspx");
        }

        protected void btnSecurityTryIt_Click(object sender, EventArgs e)
        {
            Response.Redirect("SecurityTryIt.aspx");
        }
    }  
}