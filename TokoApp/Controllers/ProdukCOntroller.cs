using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TokoApp.Models;
using Microsoft.EntityFrameworkCore;

namespace TokoApp.Controllers
{
    public class ProdukController
    {
        private AppDbContext _db = new AppDbContext();

        // Method ORM sebelumnya
        public List<Produk> GetAll()
        {
            return _db.Produk.ToList();
        }
        public void TambahStoredProcedure(string nama, decimal harga, int stok)
        {
            
            _db.Database.ExecuteSqlRaw(
                "SELECT tambah_produk({0}, {1}, {2})",
                nama, harga, stok
            );
        }
    }
}