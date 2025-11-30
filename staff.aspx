<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="staff.aspx.cs" Inherits="assignment_5.staff" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div style="border:1px solid black; width:500px; height: 300px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px">
                <h1>Staff Member Access</h1>
                <p>Welcome, Staff Member! Please choose an option below:</p>
                <asp:Button ID="BtnAddUser" runat="server" Text="Add User" OnClick="BtnAddUser_Click" />
                <br /><br />
                <asp:Button ID="BtnChangeCredentials" runat="server" Text="Change User Credentials" OnClick="BtnChangeCredentials_Click" />
            </div>
        </div>
    </form>
</body>
</html>
