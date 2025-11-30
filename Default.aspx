<%@ Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="assignment_5._Default" %>

<!DOCTYPE html> 
<html xmlns="http://ww.w3.org/1999/xhtml"> 
    <head runat="server"> 
        <title>Hobby Tracker</title>
        <body> 
            <form id="form2" runat="server">
            <formview id="form1" runat="server"> 
                <div style="border:1px solid black; width:500px; height: 300px; padding: 10px; margin: 0 auto; text-align: center; margin-top: 200px; background-color: lightblue">
                    <h1>Hobby Tracker</h1>

                    

                    <p>
                        This web application will help users track their hobbies and habits
                        for example playing video games, doing homework, etc. 
                    </p>

               
            </formview>
                <asp:Button ID="btnShowAppStartTime" runat="server" Text="Show Application Start Time" OnClick="btnShowAppStartTime_Click" />
              
                <asp:Label ID="lblShowStartTime" runat="server" Text=""></asp:Label>


                <header>Are you a user or a Staff memeber?</header>
             
                <asp:Button ID="Button1" runat="server" Text="Member" OnClick="btnMemberClick"/>
                <asp:Button ID="Button2" runat="server" Text="Staff" OnClick="Button2_Click" />

                <br />

          
                <br />
                <asp:Button ID="btnCookieTryIt" runat="server" Text="Try Cookies" OnClick="btnCookieTryIt_Click" />
                
                <asp:Button ID="btnSecurityTryIt" runat="server" Text="Security Features" OnClick="btnSecurityTryIt_Click" />
                


</div> 
            </form>
            </body>
    </head>
</html>

   
