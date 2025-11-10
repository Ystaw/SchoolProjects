<%@ Page Title="Студенты" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="labris.Students" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Список студентов</h2>

 <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="False" 
    DataKeyNames="StudentID" 
    OnRowEditing="gvStudents_RowEditing"
    OnRowUpdating="gvStudents_RowUpdating"
    OnRowCancelingEdit="gvStudents_RowCancelingEdit"
    OnRowDeleting="gvStudents_RowDeleting">

    <Columns>
        <asp:TemplateField HeaderText="Имя">
            <ItemTemplate>
                <%# Eval("FirstName") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtFirstName" runat="server" Text='<%# Bind("FirstName") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Фамилия">
            <ItemTemplate>
                <%# Eval("LastName") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtLastName" runat="server" Text='<%# Bind("LastName") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="EnrollmentDate" HeaderText="Дата зачисления" DataFormatString="{0:yyyy-MM-dd}" ReadOnly="True" />

        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
    </Columns>
</asp:GridView>

    <br />
    <asp:Button ID="btnAddStudent" runat="server" Text="Добавить студента" OnClick="btnAddStudent_Click" />
</asp:Content>
