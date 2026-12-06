using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CakeSystem.Infrastructure.PostgreSQL.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentColumnToOrderHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "OrdersStatusHistory",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comment",
                table: "OrdersStatusHistory");
        }
    }
}
