
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="assignment_5.register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register New User</title>
</head>
<body>
    <form id="form1" runat="server">
       <div style="border:1px solid black; width:400px; height: 400px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px">
           
            <h1>Sign up</h1>
           
        <p>
 Name:
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        </p>
            <p>
            Email:
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        </p>
            <p>
            Password:<asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        </p>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Sign Up" Width="279px" />
            </div>
    </form>
</body>
</html>
