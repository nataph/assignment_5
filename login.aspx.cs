using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both email and password.";
                return;
            }

            string hashedPassword = SecurityHelper.CreatePasswordHash(password);

            if (IsValidUser(email, password))
            {
                Session["UserEmail"] = SecurityHelper.EncryptText(email, "userSessionKey");
                Session["IsAuthenticated"] = true;

                Response.Redirect("MemberLoggedIn.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid email or password. Please try again.";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        private bool IsValidUser(string email, string password)
        {
            // Test
            var demoUsers = new Dictionary<string, string>
            {
                { "user1", "password123" },
                { "test1", "test123" },
                { "admin1", "admin123" }
            };

            return demoUsers.ContainsKey(email.ToLower()) && demoUsers[email.ToLower()] == password;
        }

    }
}