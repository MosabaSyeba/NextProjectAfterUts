using NextProjectAfterUTS.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace NextProjectAfterUTS.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor untuk Dependency Injection
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- DbSet (Tabel Database) ---
        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Course> Courses { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Konfigurasi Relasi One-to-Many (CASCADE Relationship) ---
            // Ini sudah dikonfigurasi sebagai cascade secara default oleh EF Core,
            // yang berarti Course terkait akan ikut terhapus jika Trainer dihapus.
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Trainer)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TrainerId);

            // --- SEED DATA UNTUK TRAINER (15 Data) ---
            modelBuilder.Entity<Trainer>().HasData(
                new Trainer { Id = 1, Name = "Dani", Skill = "Backend Development (C#/.NET)", Email = "budi.h@codingacademy.com" },
                new Trainer { Id = 2, Name = "Euginia", Skill = "Frontend Development (React/JS)", Email = "sitiko@codingacademy.com" },
                new Trainer { Id = 3, Name = "Axel", Skill = "Grammar & Test Prep (TOEFL/IELTS)", Email = "john.s@englishpro.com" },
                new Trainer { Id = 4, Name = "Imardin", Skill = "General English & Speaking/Writing", Email = "maria.l@englishpro.com" },
                new Trainer { Id = 5, Name = "Syeba", Skill = "Mobile Development (Flutter/Dart)", Email = "ahmad.d@mobiledev.com" },
                new Trainer { Id = 6, Name = "Veronava", Skill = "Design (UI/UX)", Email = "dewi.f@designhub.com" },
                new Trainer { Id = 7, Name = "Amora", Skill = "Data & Database Management (SQL)", Email = "teguh.s@dataexperts.com" },
                new Trainer { Id = 8, Name = "Jaini", Skill = "Cloud Services (AWS/Azure)", Email = "lisa.g@cloudtech.com" },
                new Trainer { Id = 9, Name = "Ria", Skill = "Data Science & Machine Learning", Email = "rizky.f@aidata.com" },
                new Trainer { Id = 10, Name = "Kimberly", Skill = "Finance & Business Modeling", Email = "nina.p@financehub.com" },
                new Trainer { Id = 11, Name = "Hans", Skill = "Soft Skills & Public Speaking", Email = "kevin.c@communication.com" },
                new Trainer { Id = 12, Name = "Allo", Skill = "Fullstack NodeJS/MERN", Email = "zahra.s@webdev.com" },
                new Trainer { Id = 13, Name = "Roman", Skill = "Cyber Security & Networking", Email = "hadi.w@securitas.com" },
                new Trainer { Id = 14, Name = "Rido", Skill = "Business English & TOEIC/IELTS", Email = "clara.a@englishpro.com" },
                new Trainer { Id = 15, Name = "Hendrik", Skill = "Game Development (Unity/C#)", Email = "doni.s@gametech.com" }
            );

            // --- SEED DATA UNTUK COURSE (16 Data, Tema Open Course) ---
            modelBuilder.Entity<Course>().HasData(
                // TECHNOLOGY & DEVELOPMENT
                new Course { Id = 1, Title = "Bootcamp Back-End .NET Core", Description = "Mempelajari fundamental dan implementasi Web API RESTful dengan .NET 8.", DurationHours = 40, Price = 150000.00m, TrainerId = 1 },
                new Course { Id = 2, Title = "Spesialisasi Front-End React JS", Description = "Pelatihan mendalam membangun Single Page Application modern dengan React.", DurationHours = 35, Price = 300000.00m, TrainerId = 2 },
                new Course { Id = 7, Title = "Mobile Dev: Flutter Multi-Platform", Description = "Menciptakan aplikasi mobile profesional untuk iOS dan Android dengan Flutter.", DurationHours = 60, Price = 450000.00m, TrainerId = 5 },
                new Course { Id = 8, Title = "Dasar-Dasar Figma (UI/UX)", Description = "Panduan praktis untuk mendesain user interface yang intuitif.", DurationHours = 20, Price = 95000.00m, TrainerId = 6 },
                new Course { Id = 9, Title = "Administrasi Database SQL", Description = "Menguasai manajemen, query kompleks, dan optimasi kinerja database.", DurationHours = 35, Price = 320000.00m, TrainerId = 7 },
                new Course { Id = 10, Title = "Pengantar Cloud Computing (AWS)", Description = "Mengenal konsep dasar dan layanan utama AWS untuk pemula.", DurationHours = 45, Price = 400000.00m, TrainerId = 8 },
                new Course { Id = 11, Title = "Python for Data Science", Description = "Pelajari analisis data, visualisasi, dan Machine Learning menggunakan Python.", DurationHours = 50, Price = 500000.00m, TrainerId = 9 },
                new Course { Id = 13, Title = "Fullstack Mastery (MERN Stack)", Description = "Proyek akhir membangun aplikasi web lengkap menggunakan MERN.", DurationHours = 80, Price = 750000.00m, TrainerId = 12 },
                new Course { Id = 15, Title = "Game Development: Unity 3D", Description = "Dasar-dasar pembuatan game 3D interaktif menggunakan Unity Engine.", DurationHours = 55, Price = 600000.00m, TrainerId = 15 },

                // ENGLISH LANGUAGE & SOFT SKILLS
                new Course { Id = 3, Title = "English: Grammar Fundamental", Description = "Penguasaan mendalam Tenses, Part of Speech, dan struktur kalimat (Grammar).", DurationHours = 20, Price = 90000.00m, TrainerId = 3 },
                new Course { Id = 4, Title = "TOEFL ITP/iBT Prep Course", Description = "Strategi komprehensif untuk skor tinggi di semua sesi tes TOEFL.", DurationHours = 50, Price = 550000.00m, TrainerId = 3 },
                new Course { Id = 5, Title = "Intensive Speaking & Fluency", Description = "Latihan berbicara (Speaking) untuk meningkatkan kelancaran dan kepercayaan diri.", DurationHours = 30, Price = 120000.00m, TrainerId = 4 },
                new Course { Id = 6, Title = "IELTS Academic Complete Prep", Description = "Fokus pada semua modul tes IELTS (Reading, Writing, Listening, Speaking).", DurationHours = 60, Price = 650000.00m, TrainerId = 3 },
                new Course { Id = 14, Title = "Business English Communication", Description = "Kursus komunikasi formal, meeting, dan penulisan email bisnis.", DurationHours = 30, Price = 250000.00m, TrainerId = 14 },
                new Course { Id = 16, Title = "Academic Writing in English", Description = "Teknik penulisan esai, proposal, dan laporan akademis (Writing).", DurationHours = 40, Price = 350000.00m, TrainerId = 14 },
                new Course { Id = 12, Title = "Mastering Public Speaking", Description = "Meningkatkan kemampuan presentasi, persuasi, dan komunikasi efektif.", DurationHours = 20, Price = 175000.00m, TrainerId = 11 }
            );
        }
    }
}
