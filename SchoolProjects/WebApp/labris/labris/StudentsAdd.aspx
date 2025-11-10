<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentsAdd.aspx.cs" Inherits="labris.StudentsAdd" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Добавить студента</h2>

    <asp:DetailsView ID="dvStudent" runat="server" AutoGenerateRows="False" DefaultMode="Insert"
        OnItemInserting="dvStudent_ItemInserting">
        <Fields>
            <asp:BoundField DataField="FirstName" HeaderText="Имя" />
            <asp:BoundField DataField="LastName" HeaderText="Фамилия" />
            <asp:BoundField DataField="EnrollmentDate" HeaderText="Дата поступления" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:CommandField ShowInsertButton="True" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
