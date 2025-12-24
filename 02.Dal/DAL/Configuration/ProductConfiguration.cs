using Entities.TableModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Configuration
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Id).HasColumnType("int").UseIdentityColumn(1, 1);
            builder.Property(x => x.Name).IsRequired().HasColumnType("nvarchar").HasMaxLength(250).IsUnicode();
            builder.Property(x => x.Description).IsRequired().HasColumnType("nvarchar(max)").IsUnicode();
            builder.Property(x => x.Price).IsRequired().HasColumnType("float");
            builder.Property(x => x.Stock).IsRequired().HasColumnType("int");


            builder.Property(x => x.Deleted).HasColumnType("int").HasDefaultValue(0);
            builder.HasIndex(x => new { x.Name, x.Deleted }).IsUnique().HasDatabaseName("idx_Name_Deleted");
        }
    }
}
