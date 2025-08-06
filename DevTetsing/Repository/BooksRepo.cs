using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using DevTetsing.Interface;
using DevTetsing.Models;
using DevTetsing.Data;
using Dapper;
using System.Linq;

namespace DevTetsing.Repository
{
    public class BooksRepo: IBooks
    {
        private readonly DbContext context;
        public BooksRepo(DbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Books>> fetch()
        {

            using (var conn = context.CreateConnection())
            {
                string q = @"
                select a.*,b.category_name from is_library_books a inner join
                is_library_category b on a.category=b.id";
                var result = await conn.QueryAsync<Books>(sql: q);
                return result;
            }
        }

        public async Task<Books> save(Books data)
        {
            using (var conn = context.CreateConnection())
            {
                var q = @"
                        insert into is_library_books 
                        (title,description,author,category,create_by)
                        values
                        (@title,@description,@author,@category_id,@create_by)";
                var result = await conn.QueryAsync<dynamic>(sql: q, data);
                return data;
            }
        }
    }
}
