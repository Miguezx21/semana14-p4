using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana14_p4.Data
{
    public class DatabaseService
    {
        public readonly SQLiteAsyncConnection _db;

        public DatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Models.Medicamento>().Wait(); //REVISAR
        }

        public Task<List<Models.Medicamento>> GetMedicamentosAsync() =>
            _db.Table<Models.Medicamento>().ToListAsync();
        
        public Task<int> SaveMedicamentoAsync(Models.Medicamento medicamento) =>
            medicamento.Id != 0 ? _db.UpdateAsync(medicamento) : _db.InsertAsync(medicamento);

        public Task<int> DeleteMedicamentoAsync(Models.Medicamento medicamento) =>
            _db.DeleteAsync(medicamento);

    }
}
