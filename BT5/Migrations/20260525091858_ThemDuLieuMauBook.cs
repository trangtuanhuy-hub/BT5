using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BT5.Migrations
{
    /// <inheritdoc />
    public partial class ThemDuLieuMauBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
            { 1, "Cuộc sống" },
            { 2, "Lập trình" },
            { 3, "Sức khỏe" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[]
                {
            "BookId",
            "Title",
            "Author",
            "Description",
            "ImageUrl",
            "Price",
            "CategoryId"
                },
                values: new object[,]
                {
            {
                1,
                "Cuộc Sống Rất Giống Cuộc Đời",
                "Hai Do",
                "Một cuốn sách nhẹ nhàng giúp người đọc suy ngẫm về cuộc sống, tình yêu và những điều bình dị xung quanh.",
                "/images/book1.jpg",
                61000m,
                1
            },
            {
                2,
                "Lập Trình C# Cơ Bản",
                "Nguyễn Văn A",
                "Sách hướng dẫn lập trình C# từ cơ bản đến nâng cao, phù hợp cho sinh viên mới bắt đầu học lập trình.",
                "/images/book2.jpg",
                95000m,
                2
            },
            {
                3,
                "Java Cơ Bản",
                "Trần Văn B",
                "Giáo trình nhập môn Java, trình bày các kiến thức cơ bản về biến, hàm, lớp, đối tượng và lập trình hướng đối tượng.",
                "/images/book3.jpg",
                120000m,
                2
            },
            {
                4,
                "Sống Khỏe Mỗi Ngày",
                "Lê Thị C",
                "Cuốn sách chia sẻ các phương pháp chăm sóc sức khỏe, ăn uống khoa học và duy trì lối sống lành mạnh.",
                "/images/book4.jpg",
                80000m,
                3
            }
                });
        }
    }
}
