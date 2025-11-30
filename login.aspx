<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="assignment_5.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
       

        <div style="border:1px solid black; width:500px; height: 200px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px">
            <h1>Login</h1>
            <asp:Label ID="Label1" runat="server" Text="Email"></asp:Label><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label><asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" Width="100px" Height="30px" />
            <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
            <asp:Button ID="btnBack" runat="server" Text="Back to Main" OnClick="btnBack_Click" Width="100px" Height="30px" />
            
        </div>
            
         
    </form>
</body>
</html>
