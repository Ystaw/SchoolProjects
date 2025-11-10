<%@ Page Title="Курсы" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="labris.Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Курсы кафедры</h2>

    <asp:DropDownList ID="ddlDepartments" runat="server" AutoPostBack="true" 
        OnSelectedIndexChanged="ddlDepartments_SelectedIndexChanged">
    </asp:DropDownList>

    <br /><br />

    <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="False" ShowHeader="True">
        <Columns>
            <asp:BoundField DataField="CourseName" HeaderText="Название курса" />
            <asp:BoundField DataField="Credits" HeaderText="Кредиты" />
        </Columns>
    </asp:GridView>
</asp:Content>
