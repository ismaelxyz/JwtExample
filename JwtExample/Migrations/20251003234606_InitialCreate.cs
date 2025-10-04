using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JwtExample.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration was created as a baseline for an existing database.
            // Leave empty so applying the migration will record it in __EFMigrationsHistory
            // without trying to recreate existing schema objects.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op: baseline migration should not attempt to drop existing objects.
        }
    }
}
