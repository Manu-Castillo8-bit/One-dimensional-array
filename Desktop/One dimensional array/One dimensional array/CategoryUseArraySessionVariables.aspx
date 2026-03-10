<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CategoryUseArraySessionVariables.aspx.cs" Inherits="One_dimensional_array.CategoryUseArraySessionVariables" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="background-color: #009999">

            <asp:Label ID="Label1" runat="server" Text="Use Category Array"></asp:Label>
            <br />
            <br />
            <asp:TextBox ID="txtIndex" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnLookup" runat="server" OnClick="btnLookup_Click" Text="Lookup" />
            <asp:Label ID="lblCategory" runat="server" Text="Racquets"></asp:Label>

        </div>
    </form>
</body>
</html>
