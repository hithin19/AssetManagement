using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIssueMaintenanceProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IssueID",
                table: "t_maintenance",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_maintenance_IssueID",
                table: "t_maintenance",
                column: "IssueID");

            migrationBuilder.AddForeignKey(
                name: "FK_t_maintenance_t_issues_IssueID",
                table: "t_maintenance",
                column: "IssueID",
                principalTable: "t_issues",
                principalColumn: "IssueID");

            migrationBuilder.Sql(@"
IF OBJECT_ID('sp_LogIssue', 'P') IS NOT NULL
    DROP PROCEDURE sp_LogIssue;

EXEC(N'
CREATE PROCEDURE sp_LogIssue
    @AssetID INT,
    @ReportedByUserID INT,
    @Description NVARCHAR(MAX),
    @RequiresRepair BIT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IssueID INT;

    INSERT INTO t_issues 
        (AssetID, ReportedByUserID, Description, ReportedDate, Status, CreatedAt)
    VALUES 
        (@AssetID, @ReportedByUserID, @Description, SYSUTCDATETIME(), ''Open'', SYSUTCDATETIME());

    SET @IssueID = SCOPE_IDENTITY();

    IF @RequiresRepair = 1
    BEGIN
        INSERT INTO t_maintenance 
            (AssetID, IssueID, Description, Status, CreatedAt)
        VALUES 
            (@AssetID, @IssueID, ''Auto-created from Issue'', ''Scheduled'', SYSUTCDATETIME());

        UPDATE t_assets 
        SET Status = ''InRepair'', UpdatedAt = SYSUTCDATETIME()
        WHERE AssetID = @AssetID;
    END
END
');
");
            migrationBuilder.Sql(@"
IF OBJECT_ID('sp_CompleteMaintenance', 'P') IS NOT NULL
    DROP PROCEDURE sp_CompleteMaintenance;

EXEC(N'
CREATE PROCEDURE sp_CompleteMaintenance
    @MaintenanceID INT,
    @CompletedDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE t_maintenance
    SET Status = ''Completed'',
        CompletedDate = @CompletedDate,
        UpdatedAt = SYSUTCDATETIME()
    WHERE MaintenanceID = @MaintenanceID;

    DECLARE @AssetID INT;
    DECLARE @IssueID INT;

    SELECT 
        @AssetID = AssetID,
        @IssueID = IssueID
    FROM t_maintenance
    WHERE MaintenanceID = @MaintenanceID;

    IF @AssetID IS NOT NULL
    BEGIN
        UPDATE t_assets
        SET Status = ''Available'',
            UpdatedAt = SYSUTCDATETIME()
        WHERE AssetID = @AssetID;
    END

    IF @IssueID IS NOT NULL
    BEGIN
        UPDATE t_issues
        SET Status = ''Closed'',
            UpdatedAt = SYSUTCDATETIME()
        WHERE IssueID = @IssueID;
    END
END
');
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_t_maintenance_t_issues_IssueID",
                table: "t_maintenance");

            migrationBuilder.DropIndex(
                name: "IX_t_maintenance_IssueID",
                table: "t_maintenance");

            migrationBuilder.DropColumn(
                name: "IssueID",
                table: "t_maintenance");
        }
    }
}
