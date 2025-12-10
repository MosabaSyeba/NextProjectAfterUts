using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NextProjectAfterUTS.Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Skill = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PhotoUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    DurationHours = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    TrainerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Trainers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Trainers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Trainers",
                columns: new[] { "Id", "Email", "Name", "PhotoUrl", "Skill" },
                values: new object[,]
                {
                    { 1, "budi.h@codingacademy.com", "Dani", null, "Backend Development (C#/.NET)" },
                    { 2, "sitiko@codingacademy.com", "Euginia", null, "Frontend Development (React/JS)" },
                    { 3, "john.s@englishpro.com", "Axel", null, "Grammar & Test Prep (TOEFL/IELTS)" },
                    { 4, "maria.l@englishpro.com", "Imardin", null, "General English & Speaking/Writing" },
                    { 5, "ahmad.d@mobiledev.com", "Syeba", null, "Mobile Development (Flutter/Dart)" },
                    { 6, "dewi.f@designhub.com", "Veronava", null, "Design (UI/UX)" },
                    { 7, "teguh.s@dataexperts.com", "Amora", null, "Data & Database Management (SQL)" },
                    { 8, "lisa.g@cloudtech.com", "Jaini", null, "Cloud Services (AWS/Azure)" },
                    { 9, "rizky.f@aidata.com", "Ria", null, "Data Science & Machine Learning" },
                    { 10, "nina.p@financehub.com", "Kimberly", null, "Finance & Business Modeling" },
                    { 11, "kevin.c@communication.com", "Hans", null, "Soft Skills & Public Speaking" },
                    { 12, "zahra.s@webdev.com", "Allo", null, "Fullstack NodeJS/MERN" },
                    { 13, "hadi.w@securitas.com", "Roman", null, "Cyber Security & Networking" },
                    { 14, "clara.a@englishpro.com", "Rido", null, "Business English & TOEIC/IELTS" },
                    { 15, "doni.s@gametech.com", "Hendrik", null, "Game Development (Unity/C#)" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Description", "DurationHours", "Price", "Title", "TrainerId" },
                values: new object[,]
                {
                    { 1, "Mempelajari fundamental dan implementasi Web API RESTful dengan .NET 8.", 40, 150000.00m, "Bootcamp Back-End .NET Core", 1 },
                    { 2, "Pelatihan mendalam membangun Single Page Application modern dengan React.", 35, 300000.00m, "Spesialisasi Front-End React JS", 2 },
                    { 3, "Penguasaan mendalam Tenses, Part of Speech, dan struktur kalimat (Grammar).", 20, 90000.00m, "English: Grammar Fundamental", 3 },
                    { 4, "Strategi komprehensif untuk skor tinggi di semua sesi tes TOEFL.", 50, 550000.00m, "TOEFL ITP/iBT Prep Course", 3 },
                    { 5, "Latihan berbicara (Speaking) untuk meningkatkan kelancaran dan kepercayaan diri.", 30, 120000.00m, "Intensive Speaking & Fluency", 4 },
                    { 6, "Fokus pada semua modul tes IELTS (Reading, Writing, Listening, Speaking).", 60, 650000.00m, "IELTS Academic Complete Prep", 3 },
                    { 7, "Menciptakan aplikasi mobile profesional untuk iOS dan Android dengan Flutter.", 60, 450000.00m, "Mobile Dev: Flutter Multi-Platform", 5 },
                    { 8, "Panduan praktis untuk mendesain user interface yang intuitif.", 20, 95000.00m, "Dasar-Dasar Figma (UI/UX)", 6 },
                    { 9, "Menguasai manajemen, query kompleks, dan optimasi kinerja database.", 35, 320000.00m, "Administrasi Database SQL", 7 },
                    { 10, "Mengenal konsep dasar dan layanan utama AWS untuk pemula.", 45, 400000.00m, "Pengantar Cloud Computing (AWS)", 8 },
                    { 11, "Pelajari analisis data, visualisasi, dan Machine Learning menggunakan Python.", 50, 500000.00m, "Python for Data Science", 9 },
                    { 12, "Meningkatkan kemampuan presentasi, persuasi, dan komunikasi efektif.", 20, 175000.00m, "Mastering Public Speaking", 11 },
                    { 13, "Proyek akhir membangun aplikasi web lengkap menggunakan MERN.", 80, 750000.00m, "Fullstack Mastery (MERN Stack)", 12 },
                    { 14, "Kursus komunikasi formal, meeting, dan penulisan email bisnis.", 30, 250000.00m, "Business English Communication", 14 },
                    { 15, "Dasar-dasar pembuatan game 3D interaktif menggunakan Unity Engine.", 55, 600000.00m, "Game Development: Unity 3D", 15 },
                    { 16, "Teknik penulisan esai, proposal, dan laporan akademis (Writing).", 40, 350000.00m, "Academic Writing in English", 14 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TrainerId",
                table: "Courses",
                column: "TrainerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Trainers");
        }
    }
}
