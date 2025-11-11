using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GoTogether.Infrastructure.Database{
    public class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
    {
        public DatabaseContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();

            var cs = "server=localhost;port=3306;database=gotogether_db;user=tarik;password=gotogether_pass;";

            var serverVersion = ServerVersion.AutoDetect(cs);
            optionsBuilder.UseMySql(cs, serverVersion);

            var clock = TimeProvider.System;

            return new DatabaseContext(optionsBuilder.Options, clock);
        }
    }
}