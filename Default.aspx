<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>
<html>
<head>
    <title>Quiz App</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-dark text-white">

<div class="container mt-5">
    <div class="card p-4 shadow-lg">
        <h3 id="lblQuestion" runat="server"></h3>

        <asp:RadioButtonList ID="rblOptions" runat="server" CssClass="mt-3"></asp:RadioButtonList>

        <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-primary mt-3" OnClick="btnNext_Click" />

        <h4 class="mt-3">Score: <asp:Label ID="lblScore" runat="server"></asp:Label></h4>
    </div>
</div>

</body>
</html>
