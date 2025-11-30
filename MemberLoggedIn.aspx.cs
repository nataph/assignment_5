using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class MemberLoggedIn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is authenticated
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                Response.Redirect("login.aspx");
            }

            if (!IsPostBack)
            {
                DisplayCurrentSummary();
                LoadSavedCollection();
            }
        }

        // Hobby Service Methods
        protected void btnCheckHobby_Click(object sender, EventArgs e)
        {
            try
            {
                HobbyServiceReference.IHobbyService checkHobby = new HobbyServiceReference.HobbyServiceClient();
                string hobby = txtHobby.Text.Trim();

                if (string.IsNullOrEmpty(hobby))
                {
                    lblHobbyResult.Text = "Please enter a hobby.";
                    return;
                }

                string result = checkHobby.WordCharacters(hobby);
                lblHobbyResult.Text = $"Your hobby '{hobby}' is {result} in length.";
                lblHobbyResult.CssClass = "success-message";
            }
            catch (Exception ex)
            {
                lblHobbyResult.Text = $"Error checking hobby: {ex.Message}";
            }
        }

        protected void btnSaveHobby_Click(object sender, EventArgs e)
        {
            string hobby = txtHobby.Text.Trim();
            if (!string.IsNullOrEmpty(hobby))
            {
                lblHobbyResult.Text = "Hobby Saved!";
                lblHobbyResult.CssClass = "success-message";
                // You could also save this to session or database
                Session["UserHobby"] = hobby;
            }
            else
            {
                lblHobbyResult.Text = "Please enter a hobby to save.";
            }
        }

        // Collection Summary Methods
        protected void btnSaveCollection_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string recentPurchase = txtRecentPurchase.Text.Trim();

                if (!decimal.TryParse(txtTotalValue.Text, out decimal totalValue))
                {
                    lblCollectionMessage.Text = "Please enter a valid number for Total Value.";
                    return;
                }

                if (!int.TryParse(txtItemCount.Text, out int itemCount))
                {
                    lblCollectionMessage.Text = "Please enter a valid number for Item Count.";
                    return;
                }

                if (string.IsNullOrEmpty(username))
                {
                    lblCollectionMessage.Text = "Please enter a collector name.";
                    return;
                }

                // Save to cookie using CookieHelper
                CookieHelper.SaveCollectionSummary(username, recentPurchase, totalValue, itemCount);

                lblCollectionMessage.Text = "Collection summary saved successfully!";
                lblCollectionMessage.CssClass = "success-message";
                DisplayCurrentSummary();
            }
            catch (Exception ex)
            {
                lblCollectionMessage.Text = $"Error saving collection: {ex.Message}";
            }
        }

        protected void btnLoadCollection_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSavedCollection();
                lblCollectionMessage.Text = "Collection summary loaded successfully!";
                lblCollectionMessage.CssClass = "success-message";
            }
            catch (Exception ex)
            {
                lblCollectionMessage.Text = $"Error loading collection: {ex.Message}";
            }
        }

        protected void btnClearCollection_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear cookies using CookieHelper
                CookieHelper.DeleteCollectionSummary();

                // Clear form fields
                txtUsername.Text = "";
                txtRecentPurchase.Text = "";
                txtTotalValue.Text = "0";
                txtItemCount.Text = "0";

                lblCollectionMessage.Text = "Collection summary cleared successfully!";
                lblCollectionMessage.CssClass = "success-message";
                DisplayCurrentSummary();
            }
            catch (Exception ex)
            {
                lblCollectionMessage.Text = $"Error clearing collection: {ex.Message}";
            }
        }

        // Navigation Methods
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear session
            Session.Clear();
            Session.Abandon();

            // Redirect to login page
            Response.Redirect("login.aspx");
        }

        protected void btnBackToMain_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        // Helper Methods
        private void DisplayCurrentSummary()
        {
            var (username, recentPurchase, totalValue, itemCount) = CookieHelper.LoadCollectionSummary();

            if (!string.IsNullOrEmpty(username))
            {
                lblCurrentSummary.Text = $"<strong>Current Saved Summary:</strong><br/>" +
                                       $"Collector: {username}<br/>" +
                                       $"Recent Purchase: {recentPurchase}<br/>" +
                                       $"Total Value: ${totalValue}<br/>" +
                                       $"Item Count: {itemCount}";
            }
            else
            {
                lblCurrentSummary.Text = "<strong>No collection summary saved.</strong>";
            }
        }

        private void LoadSavedCollection()
        {
            var (username, recentPurchase, totalValue, itemCount) = CookieHelper.LoadCollectionSummary();

            if (!string.IsNullOrEmpty(username))
            {
                txtUsername.Text = username;
                txtRecentPurchase.Text = recentPurchase;
                txtTotalValue.Text = totalValue.ToString();
                txtItemCount.Text = itemCount.ToString();
            }
        }
    }
}