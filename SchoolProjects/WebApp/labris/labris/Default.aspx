<%@ Page Title="Главная" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="labris.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Добро пожаловать в учебную систему</h2>
    <p>Выберите раздел для работы:</p>

    <asp:Button ID="btnStudents" runat="server" Text="Студенты" OnClick="btnStudents_Click" CssClass="btn" />
    <asp:Button ID="btnCourses" runat="server" Text="Курсы" OnClick="btnCourses_Click" CssClass="btn" />

</asp:Content>