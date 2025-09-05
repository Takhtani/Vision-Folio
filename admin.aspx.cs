using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Portfolio
{
    public partial class Contacts : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["Portfolio_con_info"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMessages();
        }

        private void LoadMessages()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Email, Subject, Message, CreatedAt, Status FROM ContactMessages ORDER BY CreatedAt DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvMessages.DataSource = dt;
                gvMessages.DataBind();
            }

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            lblAlert.Visible = false;
        }

        protected void gvMessages_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMessages.PageIndex = e.NewPageIndex;
            LoadMessages();
        }

        protected void gvMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            string status = gvMessages.SelectedDataKey.Values["Status"].ToString();
            ddlStatus.SelectedValue = status;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gvMessages.SelectedDataKey != null)
            {
                int id = Convert.ToInt32(gvMessages.SelectedDataKey.Values["Id"]);
                string newStatus = ddlStatus.SelectedValue;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE ContactMessages SET Status=@Status WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Status updated successfully!", "success");
                LoadMessages();
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (gvMessages.SelectedDataKey != null)
            {
                int id = Convert.ToInt32(gvMessages.SelectedDataKey.Values["Id"]);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ContactMessages WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Message deleted successfully!", "danger");
                LoadMessages();
            }
        }

        // ✅ Helper to show alerts
        private void ShowAlert(string message, string type)
        {
            lblAlert.Text = $"<div class='alert alert-{type} mt-3'>{message}</div>";
            lblAlert.Visible = true;
        }
    }
}
