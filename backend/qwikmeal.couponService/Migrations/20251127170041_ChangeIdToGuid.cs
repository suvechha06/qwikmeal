using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace qwikmeal.couponService.Migrations
{
    /// <inheritdoc />
    public partial class ChangeIdToGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ensure UUID generator is available
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS \"pgcrypto\";");

            // Add a temporary uuid column, populate it with generated UUIDs, and make it non-null
            migrationBuilder.Sql("ALTER TABLE \"Coupons\" ADD COLUMN \"CouponId_tmp\" uuid;");
            migrationBuilder.Sql("UPDATE \"Coupons\" SET \"CouponId_tmp\" = gen_random_uuid();");
            migrationBuilder.Sql("ALTER TABLE \"Coupons\" ALTER COLUMN \"CouponId_tmp\" SET NOT NULL;");

            // Replace primary key column: drop PK, drop old int column, rename tmp column and recreate PK
            migrationBuilder.DropPrimaryKey(name: "PK_Coupons", table: "Coupons");
            migrationBuilder.Sql("ALTER TABLE \"Coupons\" DROP COLUMN \"CouponId\";");
            migrationBuilder.Sql("ALTER TABLE \"Coupons\" RENAME COLUMN \"CouponId_tmp\" TO \"CouponId\";");
            migrationBuilder.AddPrimaryKey(name: "PK_Coupons", table: "Coupons", column: "CouponId");

            // Set default for new UUID PKs for future inserts
            migrationBuilder.Sql("ALTER TABLE \"Coupons\" ALTER COLUMN \"CouponId\" SET DEFAULT gen_random_uuid();");

            // Clear existing data and insert seed rows using GUIDs
            migrationBuilder.Sql("DELETE FROM \"Coupons\";");
            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "CouponId", "CouponCode", "DiscountAmount", "MinimumOrderValue" },
                values: new object[,]
                {
                    { new Guid("380ed2ad-da6f-490c-bec5-489d432d7676"), "SUMMER15", 15m, 30 },
                    { new Guid("884fb548-c893-4521-a316-7c82c37c6de7"), "WELCOME10", 10m, 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverting this migration automatically is not supported because converting UUIDs back to integer
            // identity values would require a reliable mapping (and may cause data loss). Perform manual steps
            // if you need to revert.
            throw new NotSupportedException("Down migration for ChangeIdToGuid is not supported. Revert manually if needed.");
        }
    }
}
