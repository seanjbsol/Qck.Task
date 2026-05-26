using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qck.Task.Migrations
{
    /// <inheritdoc />
    public partial class QckTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttachmentCollections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttachmentCollections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QckTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Registration = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Fleet = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ChassisNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    SerialNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Location = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    QckTaskStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Due = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Started = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Finished = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AssignedToId = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedById = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QckTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QckTasks_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckTasks_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AttachmentCollectionId = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", nullable: false),
                    MimeType = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachments_AttachmentCollections_AttachmentCollectionId",
                        column: x => x.AttachmentCollectionId,
                        principalTable: "AttachmentCollections",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QckWorks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TaskId = table.Column<int>(type: "INTEGER", nullable: true),
                    Defect = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    WorkDone = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: true),
                    QckTaskStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    BeforeId = table.Column<int>(type: "INTEGER", nullable: true),
                    AfterId = table.Column<int>(type: "INTEGER", nullable: true),
                    AssignedToId = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedById = table.Column<string>(type: "TEXT", nullable: true),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Due = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Started = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Finished = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Quantity = table.Column<double>(type: "REAL", nullable: false),
                    Rate = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QckWorks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QckWorks_AspNetUsers_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckWorks_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckWorks_AttachmentCollections_AfterId",
                        column: x => x.AfterId,
                        principalTable: "AttachmentCollections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckWorks_AttachmentCollections_BeforeId",
                        column: x => x.BeforeId,
                        principalTable: "AttachmentCollections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckWorks_QckTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "QckTasks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QckParts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QckWorkId = table.Column<int>(type: "INTEGER", nullable: true),
                    QckTaskId = table.Column<int>(type: "INTEGER", nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    PartNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Quantity = table.Column<double>(type: "REAL", nullable: false),
                    Rate = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QckParts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QckParts_QckTasks_QckTaskId",
                        column: x => x.QckTaskId,
                        principalTable: "QckTasks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QckParts_QckWorks_QckWorkId",
                        column: x => x.QckWorkId,
                        principalTable: "QckWorks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_AttachmentCollectionId",
                table: "Attachments",
                column: "AttachmentCollectionId");

            migrationBuilder.CreateIndex(
                name: "IX_QckParts_QckTaskId",
                table: "QckParts",
                column: "QckTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_QckParts_QckWorkId",
                table: "QckParts",
                column: "QckWorkId");

            migrationBuilder.CreateIndex(
                name: "IX_QckTasks_AssignedToId",
                table: "QckTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_QckTasks_CreatedById",
                table: "QckTasks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QckWorks_AfterId",
                table: "QckWorks",
                column: "AfterId");

            migrationBuilder.CreateIndex(
                name: "IX_QckWorks_AssignedToId",
                table: "QckWorks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_QckWorks_BeforeId",
                table: "QckWorks",
                column: "BeforeId");

            migrationBuilder.CreateIndex(
                name: "IX_QckWorks_CreatedById",
                table: "QckWorks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_QckWorks_TaskId",
                table: "QckWorks",
                column: "TaskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "QckParts");

            migrationBuilder.DropTable(
                name: "QckWorks");

            migrationBuilder.DropTable(
                name: "AttachmentCollections");

            migrationBuilder.DropTable(
                name: "QckTasks");
        }
    }
}
