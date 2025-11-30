using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace assignment_5
{
    public partial class CookieTryIt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DisplayCurrentSummary();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string recentPurchase = txtRecentPurchase.Text.Trim();

                if (!decimal.TryParse(txtTotalValue.Text, out decimal totalValue))
                {
                    lblMessage.Text = "Please enter a valid number for Total Value.";
                    return;
                }

                if (!int.TryParse(txtItemCount.Text, out int itemCount))
                {
                    lblMessage.Text = "Please enter a valid number for Item Count.";
                    return;
                }

                if (string.IsNullOrEmpty(username))
                {
                    lblMessage.Text = "Please enter a collector name.";
                    return;
                }

                // Save to cookie using CookieHelper
                CookieHelper.SaveCollectionSummary(username, recentPurchase, totalValue, itemCount);

                lblMessage.Text = "Collection summary saved successfully!";
                DisplayCurrentSummary();
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error saving collection: {ex.Message}";
            }
        }

        protected void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                // Load from cookie using CookieHelper
                var (username, recentPurchase, totalValue, itemCount) = CookieHelper.LoadCollectionSummary();

                if (!string.IsNullOrEmpty(username))
                {
                    txtUsername.Text = username;
                    txtRecentPurchase.Text = recentPurchase;
                    txtTotalValue.Text = totalValue.ToString();
                    txtItemCount.Text = itemCount.ToString();

                    lblMessage.Text = "Collection summary loaded successfully!";
                    DisplayCurrentSummary();
                }
                else
                {
                    lblMessage.Text = "No saved collection found.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error loading collection: {ex.Message}";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                CookieHelper.DeleteCollectionSummary();

                txtUsername.Text = "";
                txtRecentPurchase.Text = "";
                txtTotalValue.Text = "0";
                txtItemCount.Text = "0";

                lblMessage.Text = "Collection summary cleared successfully!";
                DisplayCurrentSummary();
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Error clearing collection: {ex.Message}";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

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
                lblCurrentSummary.Text = "<strong>No collection saved.</strong>";
            }
        }
    }
}