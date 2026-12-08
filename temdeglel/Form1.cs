
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace temdeglel
{
    public partial class Form1 : Form
    {
        private readonly string folderPath =
            Path.Combine(Application.StartupPath, "Notes");

        private List<Note> notes = new List<Note>();

        private TextBox txtSearch = null!;
        private TextBox txtTitle = null!;
        private RichTextBox txtContent = null!;
        private ListBox lstNotes = null!;
        private Label lblDate = null!;

        private Button btnNew = null!;
        private Button btnSave = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;

        private Note? selectedNote = null;

        private readonly string separator = "\n---CONTENT---\n";

        public Form1()
        {
            InitializeComponent();

            Directory.CreateDirectory(folderPath);

            BuildInterface();

            LoadNotes();
        }

        // Тэмдэглэлийн загвар
        public class Note
        {
            public string Id { get; set; } = "";
            public string Title { get; set; } = "";
            public string Content { get; set; } = "";
            public DateTime Date { get; set; }

            public override string ToString()
            {
                return Title + "  (" + Date.ToString("MM/dd") + ")";
            }
        }

        // Интерфэйс үүсгэх
        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Миний тэмдэглэлийн дэвтэр";
            this.Size = new Size(1100, 720);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(238, 230, 211);
            this.Font = new Font("Segoe UI", 10);

            Label heading = new Label();
            heading.Text = "MY NOTEBOOK";
            heading.Font = new Font("Georgia", 22, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(90, 65, 45);
            heading.Location = new Point(30, 15);
            heading.Size = new Size(400, 45);
            this.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Миний хувийн тэмдэглэлийн дэвтэр";
            subtitle.Location = new Point(32, 60);
            subtitle.Size = new Size(400, 25);
            subtitle.ForeColor = Color.Gray;
            this.Controls.Add(subtitle);

            // Зүүн талын хэсэг
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(25, 100);
            leftPanel.Size = new Size(300, 550);
            leftPanel.BackColor = Color.FromArgb(248, 244, 232);
            leftPanel.Anchor = AnchorStyles.Top |
                               AnchorStyles.Bottom |
                               AnchorStyles.Left;
            this.Controls.Add(leftPanel);

            Label listLabel = new Label();
            listLabel.Text = "МИНИЙ ТЭМДЭГЛЭЛҮҮД";
            listLabel.Location = new Point(15, 15);
            listLabel.Size = new Size(260, 30);
            listLabel.Font = new Font("Georgia", 11, FontStyle.Bold);
            leftPanel.Controls.Add(listLabel);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(15, 55);
            txtSearch.Size = new Size(265, 30);
            txtSearch.PlaceholderText = "Тэмдэглэл хайх...";
            txtSearch.TextChanged += (s, e) => RefreshList();
            leftPanel.Controls.Add(txtSearch);

            lstNotes = new ListBox();
            lstNotes.Location = new Point(15, 100);
            lstNotes.Size = new Size(265, 425);
            lstNotes.Font = new Font("Georgia", 10);
            lstNotes.BackColor = Color.FromArgb(255, 252, 240);
            lstNotes.BorderStyle = BorderStyle.None;
            lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;
            leftPanel.Controls.Add(lstNotes);

            // Баруун талын цаасан хуудас
            Panel paperPanel = new Panel();
            paperPanel.Location = new Point(345, 100);
            paperPanel.Size = new Size(710, 550);
            paperPanel.BackColor = Color.FromArgb(255, 253, 242);
            paperPanel.Anchor = AnchorStyles.Top |
                                AnchorStyles.Bottom |
                                AnchorStyles.Left |
                                AnchorStyles.Right;
            this.Controls.Add(paperPanel);

            Label titleLabel = new Label();
            titleLabel.Text = "Тэмдэглэлийн гарчиг";
            titleLabel.Location = new Point(30, 20);
            titleLabel.Size = new Size(250, 25);
            titleLabel.Font = new Font("Georgia", 11, FontStyle.Bold);
            paperPanel.Controls.Add(titleLabel);

            txtTitle = new TextBox();
            txtTitle.Location = new Point(30, 50);
            txtTitle.Size = new Size(640, 35);
            txtTitle.Font = new Font("Georgia", 14, FontStyle.Bold);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.BackColor = Color.FromArgb(255, 252, 240);
            paperPanel.Controls.Add(txtTitle);

            lblDate = new Label();
            lblDate.Location = new Point(30, 100);
            lblDate.Size = new Size(400, 25);
            lblDate.ForeColor = Color.Gray;
            paperPanel.Controls.Add(lblDate);

            Label contentLabel = new Label();
            contentLabel.Text = "Өнөөдрийн тэмдэглэл";
            contentLabel.Location = new Point(30, 135);
            contentLabel.Size = new Size(300, 25);
            contentLabel.Font = new Font("Georgia", 11, FontStyle.Bold);
            paperPanel.Controls.Add(contentLabel);

            txtContent = new RichTextBox();
            txtContent.Location = new Point(30, 165);
            txtContent.Size = new Size(640, 290);
            txtContent.Font = new Font("Georgia", 12);
            txtContent.BackColor = Color.FromArgb(255, 252, 240);
            txtContent.ForeColor = Color.FromArgb(75, 65, 55);
            txtContent.BorderStyle = BorderStyle.None;
            paperPanel.Controls.Add(txtContent);

            // Товчнууд
            btnNew = CreateButton("＋ Шинэ", 30, 480);
            btnSave = CreateButton("Хадгалах", 180, 480);
            btnEdit = CreateButton("Засах", 330, 480);
            btnDelete = CreateButton("Устгах", 480, 480);

            paperPanel.Controls.Add(btnNew);
            paperPanel.Controls.Add(btnSave);
            paperPanel.Controls.Add(btnEdit);
            paperPanel.Controls.Add(btnDelete);

            btnNew.Click += BtnNew_Click;
            btnSave.Click += BtnSave_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            lblDate.Text = "Огноо: " +
                DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }

        // Товч үүсгэх
        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(125, 40);
            button.BackColor = Color.FromArgb(125, 91, 65);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            return button;
        }

        // Файлд хадгалах
        private void SaveToFile(Note note)
        {
            string filePath = Path.Combine(
                folderPath, note.Id + ".txt");

            string title = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(note.Title));

            string date = note.Date.ToString("O");

            string data = title + "\n" + date +
                          separator + note.Content;

            File.WriteAllText(filePath, data, Encoding.UTF8);
        }

        // Файлаас унших
        private void LoadNotes()
        {
            notes.Clear();

            foreach (string file in Directory.GetFiles(
                folderPath, "*.txt"))
            {
                try
                {
                    string data = File.ReadAllText(
                        file, Encoding.UTF8);

                    int first = data.IndexOf('\n');
                    int second = data.IndexOf('\n', first + 1);
                    int contentStart = data.IndexOf(separator, second);

                    if (first < 0 || second < 0 || contentStart < 0)
                        continue;

                    string titleData = data.Substring(0, first);

                    string title = Encoding.UTF8.GetString(
                        Convert.FromBase64String(titleData));

                    string dateData = data.Substring(
                        first + 1, second - first - 1);

                    DateTime date = DateTime.Parse(dateData);

                    string content = data.Substring(
                        contentStart + separator.Length);

                    Note note = new Note
                    {
                        Id = Path.GetFileNameWithoutExtension(file),
                        Title = title,
                        Content = content,
                        Date = date
                    };

                    notes.Add(note);
                }
                catch
                {
                    // Унших боломжгүй файлыг алгасна
                }
            }

            notes = notes.OrderByDescending(n => n.Date).ToList();

            RefreshList();
        }

        // Жагсаалт шинэчлэх
        private void RefreshList()
        {
            if (lstNotes == null)
                return;

            string search = txtSearch.Text.ToLower();

            lstNotes.Items.Clear();

            foreach (Note note in notes)
            {
                if (note.Title.ToLower().Contains(search) ||
                    note.Content.ToLower().Contains(search))
                {
                    lstNotes.Items.Add(note);
                }
            }
        }

        // Шинэ тэмдэглэл
        private void BtnNew_Click(object sender, EventArgs e)
        {
            selectedNote = null;

            txtTitle.Clear();
            txtContent.Clear();

            lstNotes.ClearSelected();

            lblDate.Text = "Огноо: " +
                DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            txtTitle.Focus();
        }

        // Хадгалах
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Гарчгаа оруулна уу!");
                txtTitle.Focus();
                return;
            }

            Note note = new Note
            {
                Id = Guid.NewGuid().ToString(),
                Title = txtTitle.Text.Trim(),
                Content = txtContent.Text,
                Date = DateTime.Now
            };

            SaveToFile(note);
            notes.Add(note);

            selectedNote = note;

            RefreshList();

            lblDate.Text = "Огноо: " +
                note.Date.ToString("yyyy-MM-dd HH:mm");

            MessageBox.Show("Тэмдэглэл амжилттай хадгалагдлаа!");
        }

        // Тэмдэглэл сонгох
        private void LstNotes_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            if (lstNotes.SelectedItem is Note note)
            {
                selectedNote = note;

                txtTitle.Text = note.Title;
                txtContent.Text = note.Content;

                lblDate.Text = "Огноо: " +
                    note.Date.ToString("yyyy-MM-dd HH:mm");
            }
        }

        // Засах
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedNote == null)
            {
                MessageBox.Show("Засах тэмдэглэлээ сонгоно уу!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Гарчиг хоосон байж болохгүй!");
                return;
            }

            selectedNote.Title = txtTitle.Text.Trim();
            selectedNote.Content = txtContent.Text;
            selectedNote.Date = DateTime.Now;

            SaveToFile(selectedNote);

            RefreshList();

            MessageBox.Show("Тэмдэглэл амжилттай засагдлаа!");
        }

        // Устгах
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedNote == null)
            {
                MessageBox.Show("Устгах тэмдэглэлээ сонгоно уу!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Энэ тэмдэглэлийг устгах уу?",
                "Баталгаажуулалт",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string filePath = Path.Combine(
                    folderPath, selectedNote.Id + ".txt");

                if (File.Exists(filePath))
                    File.Delete(filePath);

                notes.Remove(selectedNote);
                selectedNote = null;

                txtTitle.Clear();
                txtContent.Clear();

                RefreshList();

                lblDate.Text = "Огноо: " +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                MessageBox.Show("Тэмдэглэл устгагдлаа!");
            }
        }
    }
}
