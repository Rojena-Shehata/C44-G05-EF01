using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Numerics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal a = 22m;
            #region part 01 Entity FrameworkCore Overview


            //Entity FrameWorkCore => ORM 
            //PRM=> object Relational Mapper

            //Entity Framework is like bridge between database and C# language

            //DbContext, Entities
            //dbContext: represent database we work with
            //dbSet: represent tables


            ////tracking => updates  <<ddl
            ////Relations
            ////Migration
            ////Provider for database => depend on database type
            ///

            ////2 Approaches
            //Database First
            //Code First

            #endregion


            #region Part 02 Entity FrameworkCore Vs ADO.Net  Vs Dapper

            //ADO.net VS Dapper(Mini ORM) 
            ////Both don't have tracking or migrations
            ////
            //ADO.net debend on only SQL and its stored procedures and functions => Fastest
            //Dapper (Mini ORM): doesn't have tracking or migrations, Easiest and fastest in reports
            //entity+> slowest => most on productivity for readability, usability

            //=>we could use both dapper and entity framework together

            #endregion


            #region Part 03 Entity FrameworkCore (DbContext)
            ////Packages installed only one time
            ////Microsoft.EntityFrameworkCore.SqlServer
            //dbContext: root of my application 
            //-it's work as my database
            //-manage database connections
            //-tracking changes in database
            //-convert linq queries to sql depend on provider

            //connectionString
            //1. override onConfiguring

            //optionsBuilder.UseSqlServer(
            //    "server=.; " +
            //    "database=CompanyDbG01; " +
            //    "trusted_connection=true;" +
            //    "TrustServerCertificate=true");

            //integrited security =>trusted_connection
            //server=>Data_Source
            //database=>Initial Catalog


            #region Microsoft.EntityFrameworkCore.SqlServer ReadMe
            //            Microsoft.EntityFrameworkCore.SqlServer is the EF Core database provider package for Microsoft SQL Server and Azure SQL.

            //Usage
            //Call the UseSqlServer method to choose the SQL Server / Azure SQL database provider for your DbContext. For example:

            //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            //        {
            //            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MyDatabase;Trusted_Connection=True;");
            //        }
            //        Getting started with EF Core
            //        See Getting started with EF Core for more information about EF NuGet packages, including which to install when getting started.

            //Additional documentation
            //See Microsoft SQL Server EF Core Database Provider for more information about the features of this database provider
            #endregion


            #endregion


            #region Part 04 Mapping Ways (Convention)
            //mapping of classes => table mapping

            //public + numeric + itsName (Id or entityNameId) =>primary key, Identity(1,1)

            //string => nvarchar(max), non nullable
            //string? => nvarchar(max), nullable

            ////Relations by convention
            ////tables creation by convention
            ///

            ////How to create table
            //public DbSet<Employee> Employess { get; set; }
            //when add migration=> employees table will be created as table from Employee class
            #endregion


            #region Part 05 Mapping Ways (Data Annotation)
            //we use Both by Convention and by data annotation together
            #endregion


            #region Part 06 Migration
            ////Migration: instruction to synchronize between database and C# model 
            ////to track changes on object
            ////any change on code need to add new migration to change on database 
            ///
            //download from Nuget =>Microsoft.EntityFrameWork.Tools

            #region Microsoft.EntityFrameWork.Tools ReadMe <Commands>
            //            PMC Command Usage
            //Add - Migration   Adds a new migration.
            //Bundle- Migration    Creates an executable to update the database.
            //Drop - Database   Drops the database.
            //Get - DbContext   Gets information about a DbContext type.
            //Get - Help EntityFramework Displays information about Entity Framework commands.
            //Get - Migration   Lists available migrations.
            //Optimize - DbContext  Generates a compiled version of the model used by the DbContext.
            //Remove - Migration    Removes the last migration.
            //Scaffold - DbContext  Generates a DbContext and entity type classes for a specified database.
            //Script - DbContext    Generates a SQL script from the DbContext.Bypasses any migrations.
            //Script - Migration    Generates a SQL script from the migrations.
            //Update - Database Updates the database to the last migration or to a specified migration.
            #endregion

            //Tools => Nuget package Manager=> package Manager Console


            #endregion



        }
    }
}
