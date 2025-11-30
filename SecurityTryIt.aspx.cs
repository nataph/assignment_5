using System;

namespace assignment_5
{
    public partial class SecurityTryIt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnHash_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                string hashed = SecurityHelper.CreatePasswordHash(txtPassword.Text);
                lblHashResult.Text = $"Hashed: {hashed}";
            }
        }

        protected void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtTextToEncrypt.Text) && !string.IsNullOrEmpty(txtEncryptionKey.Text))
            {
                string encrypted = SecurityHelper.EncryptText(txtTextToEncrypt.Text, txtEncryptionKey.Text);
                lblEncryptResult.Text = $"Encrypted: {encrypted}";
                Session["EncryptedText"] = encrypted;
                Session["EncryptionKey"] = txtEncryptionKey.Text;
            }
        }

        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (Session["EncryptedText"] != null && Session["EncryptionKey"] != null)
            {
                string encrypted = Session["EncryptedText"].ToString();
                string key = Session["EncryptionKey"].ToString();
                string decrypted = SecurityHelper.DecryptText(encrypted, key);
                lblEncryptResult.Text = $"Decrypted: {decrypted}";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}