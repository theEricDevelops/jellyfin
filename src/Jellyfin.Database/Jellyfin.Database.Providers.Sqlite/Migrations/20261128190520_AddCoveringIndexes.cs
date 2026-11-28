using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jellyfin.Database.Providers.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class AddCoveringIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_BaseItems_PresentationUniqueKeyCover",
                table: "BaseItems",
                columns: new[] { "PresentationUniqueKey", "Type", "TopParentId", "OwnerId", "ExtraType", "PrimaryVersionId", "CleanName", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_BaseItems_Search",
                table: "BaseItems",
                columns: new[] { "Type", "TopParentId", "IsVirtualItem", "OwnerId", "ExtraType", "CleanName", "OriginalTitle", "SortName", "PrimaryVersionId", "Name", "Id" });

            // Expression index, so it cannot be declared on the entity type. Holds every column the /Persons
            // name search reads (lower(Name) for the ordering and dedup, Name for the filter, Id and PersonType
            // for the result), so the scan never reads the Peoples table rows. IX_Peoples_NameLower stays for
            // the point lookups that use it.
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS \"IX_Peoples_NameLowerCover\" ON \"Peoples\" (lower(\"Name\"), \"Name\", \"Id\", \"PersonType\");");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Peoples_NameLowerCover\";");

            migrationBuilder.DropIndex(
                name: "IX_BaseItems_PresentationUniqueKeyCover",
                table: "BaseItems");

            migrationBuilder.DropIndex(
                name: "IX_BaseItems_Search",
                table: "BaseItems");
        }
    }
}
