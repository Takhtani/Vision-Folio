<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin.aspx.cs" Inherits="Portfolio.Contacts" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin</title>
    <!-- Bootstrap & Icons -->
    <link href="assets/vendor/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="assets/vendor/bootstrap-icons/bootstrap-icons.css" rel="stylesheet" />
    <!-- SnapFolio-style Main CSS -->
    <link href="assets/css/main.css" rel="stylesheet" />
</head>
<body>

  <form id="form1" runat="server">

    <!-- === Header === -->
    <section class="d-flex align-items-center justify-content-center" style="height: 100px; background: #222;">
      <h1 class="text-light">Admin</h1>
    </section>

    <div class="container py-5">
      <!-- === Messages Grid === -->
      <asp:GridView ID="gvMessages" runat="server"
                    CssClass="table table-dark table-striped shadow"
                    AutoGenerateColumns="False"
                    EmptyDataText="No messages yet."
                    AllowPaging="True"
                    PageSize="10"
                    DataKeyNames="Id,Status"
                    OnPageIndexChanging="gvMessages_PageIndexChanging"
                    OnSelectedIndexChanged="gvMessages_SelectedIndexChanged">
        <Columns>
          <asp:CommandField ShowSelectButton="true" HeaderText="✔️" />
          <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
          <asp:BoundField DataField="Name" HeaderText="Name" />
          <asp:BoundField DataField="Email" HeaderText="Email" />
          <asp:BoundField DataField="Subject" HeaderText="Subject" />
          <asp:BoundField DataField="Message" HeaderText="Message" />
          <asp:BoundField DataField="CreatedAt" HeaderText="Received On" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
          <asp:BoundField DataField="Status" HeaderText="Status" />
        </Columns>
      </asp:GridView>

      <!-- === Actions Section === -->
      <div class="mt-4 d-flex gap-2">
        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select w-auto">
          <asp:ListItem Text="Unread" Value="Unread"></asp:ListItem>
          <asp:ListItem Text="Read" Value="Read"></asp:ListItem>
        </asp:DropDownList>

        <asp:Button ID="btnUpdate" runat="server" Text="Update Status"
                    CssClass="btn btn-warning" Enabled="false"
                    OnClick="btnUpdate_Click" />

        <asp:Button ID="btnDelete" runat="server" Text="Delete Message"
                    CssClass="btn btn-danger" Enabled="false"
                    OnClick="btnDelete_Click" />
      </div>

      <!-- === Alerts === -->
      <asp:Label ID="lblAlert" runat="server" Visible="false"></asp:Label>
    </div>

  </form>

  <!-- Footer -->
  <footer class="text-center py-3" style="background: #222; color: #aaa;">
    &copy; 2025 Ritu Portfolio. All Rights Reserved.
  </footer>

  <!-- Vendor JS Files -->
  <script src="assets/vendor/bootstrap/js/bootstrap.bundle.min.js"></script>
  <script src="assets/js/main.js"></script>
</body>
</html>
