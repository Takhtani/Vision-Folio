using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

public partial class main : Page
{
    protected void btnSend_Click(object sender, EventArgs e)
    {
        pnlSuccess.Visible = false;
        lblError.Visible = false;
        pnlLoading.Visible = true;

        try
        {
            if (Page.IsValid)
            {
                string connStr = ConfigurationManager.ConnectionStrings["Portfolio_con_info"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO ContactMessages (Name, Email, Subject, Message) VALUES (@Name, @Email, @Subject, @Message)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Subject", txtSubject.Text.Trim());
                    cmd.Parameters.AddWithValue("@Message", txtMessage.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // clear inputs
                txtName.Text = txtEmail.Text = txtSubject.Text = txtMessage.Text = "";

                pnlSuccess.Visible = true;
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "There was a problem saving your message. " + ex.Message;
            lblError.Visible = true;
        }
        finally
        {
            pnlLoading.Visible = false;
        }
    }
}
