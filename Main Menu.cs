using System.Drawing.Text;
using System.Text.Json;

namespace apoy
{
    public partial class Form1 : Form
    {
        public class Student
        {
            public string? Firstname { get; set; }
            public string? LastName { get; set; }
            public string? MiddleInitial { get; set; }
            public DateTime BirthDate { get; set; }
            public string? Gender { get; set; }
            public string? Address { get; set; }
            public string? Course { get; set; }
            public string? Year { get; set; }
            public string? Image { get; set; }
        }

        public static List<Student> students = new List<Student>();
        private static object? studentList;

        public static string PathFile = "C:\\Users\\Student\\source\\repos\\apoy\\apoy\\Students.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student_List student_list = new Student_List();
            student_list.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public static void SaveToText()
        {

        }

        public static void LoadToText()
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            Student_Registration reg = new Student_Registration();
            reg.Show();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFromTextFile();
        }

        public static void LoadFromTextFile() 
        {
            if (!File.Exists(PathFile)) return;

            string existingJson = File.ReadAllText(PathFile);
            if (string.IsNullOrWhiteSpace(existingJson)) return;

            studentList = JsonSerializer.Deserialize<List<Student>>(existingJson);
        }
        public static void SaveToTextFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            string jsonString = JsonSerializer.Serialize(studentList, options);

            File.WriteAllText(PathFile, jsonString);     
        }
    }
}
