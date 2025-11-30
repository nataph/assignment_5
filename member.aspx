<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="member.aspx.cs" Inherits="assignment_5.member" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="border:1px solid black; width:500px; height: 200px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px">

            <h1>Are you a Member?</h1>
            <p>Hello! Are you a returning member or would you like to sign up? </p>
            
                <asp:Button ID="Btnregister" runat="server" Text="Sign up" OnClick="btnRegisterClick"/>
                <asp:Button ID="BtnSignIn" runat="server" Text="Sign In" OnClick="btnSignInClick" />
                 
            

        </div>
    </form>
</body>
</html>
