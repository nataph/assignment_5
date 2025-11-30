<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MemberLoggedIn.aspx.cs" Inherits="assignment_5.MemberLoggedIn" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Dashboard</title>
    <style>
        .container {
            border: 1px solid black;
            margin: 0 auto;
            text-align: center;
            background-color: #f9f9f9;
        }
        .section {
            margin: 20px 0;
            border: 1px solid #ddd;
            border-radius: 5px;
            background-color: white;
        }
        .form-group {
            margin: 10px 0;
            text-align: center;
        }
        .label-style {
            display: inline-block;
            text-align: right;
            margin-right: 10px;
        }
        .message-style {
            color: red;
            margin: 10px 0;
            height: 20px;
        }
        .success-message {
            color: green;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Welcome, Member!</h1>
            <p>You have successfully logged in.</p>
            
            <!-- Hobby Service Section -->
            <div class="section">
                <h2>Hobby Service</h2>
                <div class="form-group">
                    <asp:Label ID="lblHobby" runat="server" Text="Enter your hobby:" CssClass="label-style"></asp:Label>
                    <asp:TextBox ID="txtHobby" runat="server" CssClass="textbox-style"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Button ID="btnCheckHobby" runat="server" Text="Check Hobby Size" OnClick="btnCheckHobby_Click" CssClass="button-style" />
                    <asp:Button ID="btnSaveHobby" runat="server" Text="Save Hobby" OnClick="btnSaveHobby_Click" CssClass="button-style" />
                </div>
                <div class="form-group">
                    <asp:Label ID="lblHobbyResult" runat="server" Text="" CssClass="message-style"></asp:Label>
                </div>
            </div>

            <!-- Collection Summary Section -->
            <div class="section">
                <h2>Collection Summary</h2>
                <asp:Label ID="lblCurrentSummary" runat="server" Text=""></asp:Label>
                
                <h3>Update Collection Summary:</h3>
                <div class="form-group">
                    <asp:Label ID="lblUsername" runat="server" Text="Collector Name:" CssClass="label-style"></asp:Label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="textbox-style"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblRecentPurchase" runat="server" Text="Recent Purchase:" CssClass="label-style"></asp:Label>
                    <asp:TextBox ID="txtRecentPurchase" runat="server" CssClass="textbox-style"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblTotalValue" runat="server" Text="Total Value: $" CssClass="label-style"></asp:Label>
                    <asp:TextBox ID="txtTotalValue" runat="server" CssClass="textbox-style"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblItemCount" runat="server" Text="Number of Items:" CssClass="label-style"></asp:Label>
                    <asp:TextBox ID="txtItemCount" runat="server" CssClass="textbox-style"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Button ID="btnSaveCollection" runat="server" Text="Save Summary" OnClick="btnSaveCollection_Click" CssClass="button-style" />
                    <asp:Button ID="btnLoadCollection" runat="server" Text="Load Summary" OnClick="btnLoadCollection_Click" CssClass="button-style" />
                    <asp:Button ID="btnClearCollection" runat="server" Text="Clear Summary" OnClick="btnClearCollection_Click" CssClass="button-style" />
                </div>
                <div class="form-group">
                    <asp:Label ID="lblCollectionMessage" runat="server" Text="" CssClass="message-style"></asp:Label>
                </div>
            </div>

            <!-- Navigation Section -->
            <div class="section">
                <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" CssClass="button-style" />
                <asp:Button ID="btnBackToMain" runat="server" Text="Back to Main" OnClick="btnBackToMain_Click" CssClass="button-style" />
            </div>
        </div>
    </form>
</body>
</html>