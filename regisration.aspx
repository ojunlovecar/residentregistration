<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="regisration.aspx.cs" Inherits="住民登録.WebForm1" %>
<html>
    <body>
        <asp:Label ID="Label1" runat="server" Text="住民登録"></asp:Label>
        <form id="form1" runat="server">
        <table>
            <tr>
                <td rowspan="2">氏名</td>
                <td>
                    <asp:TextBox ID="tbx_ujifurigana" runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="tbx_meifurigana" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><asp:TextBox ID="tbx_uji" runat="server"></asp:TextBox></td>
                <td><asp:TextBox ID="tbx_mei" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
            </tr>
            <tr>
                <td rowspan="4">住所</td>
                <td>都道府県</td>
                <td>
                        
                    <asp:DropDownList ID="ddl_pref" runat="server" OnSelectedIndexChanged="ddl_pref_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                        
                </td>
            </tr>
            <tr>
                <td>市町村</td>
                <td>
                    <asp:DropDownList ID="ddl_city" runat="server" OnSelectedIndexChanged="ddl_city_SelectedIndexChanged"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>字</td>
                <td>
                    <asp:TextBox ID="tbx_gou" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>番地・号</td>
                <td>
                    <asp:TextBox ID="tbx_banchi" runat="server"></asp:TextBox>
                </td>
            </tr>
        </table>
        </form>
    </body>
</html>
