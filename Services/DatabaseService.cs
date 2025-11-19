using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using ExamenSQLite23020058.MVVM.Models;

namespace ExamenSQLite23020058.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        async Task Init()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "Alumnos23020058.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            // Crea la tabla basada en tu modelo
            await _database.CreateTableAsync<Alum23020058>();
        }

        public async Task<List<Alum23020058>> GetAllAsync()
        {
            await Init();
            return await _database.Table<Alum23020058>().ToListAsync();
        }

        public async Task<int> SaveAsync(Alum23020058 item)
        {
            await Init();
            if (item.Id != 0)
                return await _database.UpdateAsync(item); // Actualizar
            else
                return await _database.InsertAsync(item); // Insertar
        }

        public async Task<int> DeleteAsync(Alum23020058 item)
        {
            await Init();
            return await _database.DeleteAsync(item);
        }
    }
}