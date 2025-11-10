# School Management Web Application

Учебный проект на ASP.NET Web Forms с использованием Entity Framework (Database First) для работы с базой данных школы (Students, Courses, Departments).  

---

## 📁 Структура проекта

- **Web** – основной веб-проект на ASP.NET Web Forms.  
  - **Site.Master** – мастер-страница с меню навигации.  
  - **Students.aspx** – управление студентами (CRUD).  
  - **StudentsAdd.aspx** – добавление студентов через форму/DetailsView.  
  - **Courses.aspx** – выбор кафедры и отображение связанных курсов.  
- **School.mdf** – учебная база данных с таблицами `Student`, `Course`, `Department`.  
- **SchoolModel.edmx** – Entity Framework Database First модель.  
- **SchoolEntities2** – контекст базы данных, генерируемый EF.  

---

## 🛠 Технологии

- ASP.NET Web Forms (.NET Framework)  
- Entity Framework 6 (Database First)  
- SQL Server LocalDB / MDF файл  

---

## ⚙ Настройка проекта

1. Открыть проект в Visual Studio.  
2. Убедиться, что подключение к базе данных в `Web.config` корректно:  

```xml
<connectionStrings>
    <add name="SchoolEntities2" connectionString="metadata=res://*/SchoolModel.csdl|res://*/SchoolModel.ssdl|res://*/SchoolModel.msl;provider=System.Data.SqlClient;provider connection string=&quot;Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\School.mdf;Integrated Security=True;Connect Timeout=30&quot;" providerName="System.Data.EntityClient" />
</connectionStrings>
