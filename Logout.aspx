<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="assignment_5.Logout" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Logout</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="border:1px solid black; width:500px; height: 200px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px">
            <h1>Logging Out...</h1>
            <p>You are being logged out!</p>
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>