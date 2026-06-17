using Microsoft.EntityFrameworkCore;
using OOOODAA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOOODAA
{
    public class Repoz
    {
        private readonly OooPosudaContext _context = new OooPosudaContext();// контекст для работы с бд
        public List<T> readSQL<T>(string sql) where T : class// выполнение sql запроса

        {
            return _context.Set<T>().FromSqlRaw(sql).ToList();

        }
        public int ExecuteSql(string sql)
        {
            return _context.Database.ExecuteSqlRaw(sql);
        }
        public List<T> read<T>() where T : class
        {
            _context.ChangeTracker.Clear();
            return _context.Set<T>().ToList();
        }
    }
}
