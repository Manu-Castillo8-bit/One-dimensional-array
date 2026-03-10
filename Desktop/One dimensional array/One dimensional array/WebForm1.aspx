<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="One_dimensional_array.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="background-color: #0099FF; background-image: none; border-style: none">
            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Create category array"></asp:Label>
            <br />
            <br />
            <asp:Button ID="btnCreateArray" runat="server" OnClick="btnCreateArray_Click" Text="Create Array" Width="115px" />
        </div>
    </form>
</body>
</html>
