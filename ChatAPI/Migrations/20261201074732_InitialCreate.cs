using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatAPI.Migrations;

/// <inheritdoc />
public partial class _20261201074732_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Rol = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Chats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdCliente = table.Column<int>(type: "int", nullable: false),
                IdAgente = table.Column<int>(type: "int", nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Chats", x => x.Id);
                table.ForeignKey(
                    name: "FK_Chats_Usuarios_IdAgente",
                    column: x => x.IdAgente,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Chats_Usuarios_IdCliente",
                    column: x => x.IdCliente,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Mensajes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdChat = table.Column<int>(type: "int", nullable: false),
                Texto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                EsDelAgente = table.Column<bool>(type: "bit", nullable: false),
                ChatId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Mensajes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Mensajes_Chats_ChatId",
                    column: x => x.ChatId,
                    principalTable: "Chats",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Adjuntos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdMensaje = table.Column<int>(type: "int", nullable: false),
                Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MensajeId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Adjuntos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Adjuntos_Mensajes_MensajeId",
                    column: x => x.MensajeId,
                    principalTable: "Mensajes",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Adjuntos_MensajeId",
            table: "Adjuntos",
            column: "MensajeId");

        migrationBuilder.CreateIndex(
            name: "IX_Chats_IdAgente",
            table: "Chats",
            column: "IdAgente");

        migrationBuilder.CreateIndex(
            name: "IX_Chats_IdCliente",
            table: "Chats",
            column: "IdCliente");

        migrationBuilder.CreateIndex(
            name: "IX_Mensajes_ChatId",
            table: "Mensajes",
            column: "ChatId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Adjuntos");

        migrationBuilder.DropTable(
            name: "Mensajes");

        migrationBuilder.DropTable(
            name: "Chats");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
