using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanAcc.Migrations
{
    public partial class SetSonAdminToAdminRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Users SET Role = 'Admin' WHERE Username = 'SONADMIN'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Users SET Role = 'Customer' WHERE Username = 'SONADMIN'");
        }
    }
}
