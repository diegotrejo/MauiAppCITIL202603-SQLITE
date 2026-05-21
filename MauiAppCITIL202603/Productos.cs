using MauiAppCITIL202603.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppCITIL202603
{
    public class Productos
    {
        private readonly string connectionString;
        private readonly SqliteConnection dbConnection;

        public Productos(string connectionString)
        {
            this.connectionString = connectionString;
            this.dbConnection = new SqliteConnection(connectionString);
            dbConnection.Open();

            // crear tabla si no existe
            dbConnection.Execute(@"
                CREATE TABLE IF NOT EXISTS Productos (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name        TEXT(50)    NOT NULL,
                    Stock       INTEGER     NOT NULL,
                    Price       REAL        NOT NULL,
                    Description TEXT(200)   NULL,
                    IVA         REAL        NOT NULL
                )"
            );
        }

        // implementación de CRUD para productos

        // C-rate
        public Producto Create(int id, string name, int stock, double price, string description, double iva)
        {
            var resultado = dbConnection.Execute(@"
                INSERT INTO Productos (Name, Stock, Price, Description, IVA)
                VALUES (@Name, @Stock, @Price, @Description, @IVA)",
                new { 
                    Name = name, 
                    Stock = stock, 
                    Price = price, 
                    Description = description, 
                    IVA = iva 
                }
            );

            if( resultado > 0)
            {
                var newId = dbConnection.QuerySingle<int>("SELECT last_insert_rowid()");
                return new Producto { Id = newId, Name = name, Stock = stock, Price = price, Description = description, IVA = iva };
            }
            else
            {
                return null;
            }
        }

        // R-ead
        public Producto ReadById(int id)
        {
            var resultado = dbConnection.QuerySingleOrDefault<Producto>("SELECT * FROM Productos WHERE Id = @Id", new { Id = id });
            return resultado;
        }

        public List<Producto> ReadAll()
        {
            var resultado = dbConnection.Query<Producto>("SELECT * FROM Productos ORDER BY Id");
            return resultado.ToList();
        }

        // U-pdate
        public bool Update(int id, string name, int stock, double price, string description, double iva)
        {
            var resultaddo = dbConnection.Execute(@"
                UPDATE Productos SET 
                    Name = @Name, 
                    Stock = @Stock, 
                    Price = @Price, 
                    Description = @Description, 
                    IVA = @IVA
                WHERE Id = @Id",
                new { Id = id, Name = name, Stock = stock, Price = price, Description = description, IVA = iva }
            );

            return resultaddo > 0;
        }

        // D-elete
        public bool Delete(int id)
        {
            var resultado = dbConnection.Execute("DELETE FROM Productos WHERE Id = @Id", new { Id = id });
            return resultado > 0;
        }
    }
}
