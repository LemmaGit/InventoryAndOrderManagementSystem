using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryAndOrderManagementSystem.Migrations;

/// <inheritdoc />
public partial class _20261215111627_ChangedOrderDateType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateTime>(
            name: "OrderDate",
            table: "Orders",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateOnly),
            oldType: "date");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateOnly>(
            name: "OrderDate",
            table: "Orders",
            type: "date",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "timestamp with time zone");
    }
}
