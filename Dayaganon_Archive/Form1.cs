using System.Reflection;
using System.Text.RegularExpressions;

namespace Dayaganon_Archive
{
    public partial class MainForm : Form
    {

        private List<Type> activityTypes;

        public MainForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Size = new Size(1050, 640);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Text = "Dayaganon Archive";
            AutoScaleMode = AutoScaleMode.Dpi;
            pnl_menu.AutoScroll = true;
            panel1.Width = 200;
            panel3.Height = 100;

            // Get all UserControl types that start with "Activity"
            activityTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsSubclassOf(typeof(UserControl)) && t.Name.StartsWith("Activity"))
                .OrderBy(t =>
                {
                    var match = Regex.Match(t.Name, @"\d+");
                    return match.Success ? int.Parse(match.Value) : int.MaxValue;
                })
                .ToList();

            // Create buttons dynamically
            foreach (var activity in activityTypes)
            {
                Button btn = new Button();
                pnl_menu.Controls.Add(btn);

                btn.BackColor = Color.FromArgb(199, 84, 128);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Size = new Size(pnl_menu.Width - 27, 48);
                btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                btn.Text = activity.Name.Replace("Activity", "Activity ");
                btn.Tag = activity;
                btn.Click += new EventHandler(Btn_Click);
            }

            // load the first Activity
            if (activityTypes.Any())
            {
                UserControl firstActivity = (UserControl)Activator.CreateInstance(activityTypes[0]);
                LoadActivity(firstActivity);
                lbl_Header.Text = activityTypes[0].Name;
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var activityType = btn.Tag as Type;

            if (sender is Button && activityType is Type)
            {
                lbl_Header.Text = btn.Text;
                var activtyInstance = (UserControl)Activator.CreateInstance(activityType);
                LoadActivity(activtyInstance);
            }
        }

        private void LoadActivity(UserControl act)
        {
            foreach (var item in Controls)
            {
                if (item is UserControl)
                    (item as UserControl).Dispose();
            }

            foreach (var btn in pnl_menu.Controls)
            {
                (btn as Button).BackColor = (btn as Button).Text == act.Name.Replace("Activity", "Activity ") ? Color.Teal : Color.FromArgb(199, 84, 128);
            }

            Controls.Add(act);
            act.BringToFront();
            act.Dock = DockStyle.Fill;
            act.AutoScaleMode = AutoScaleMode.Dpi;
            act.AutoScaleDimensions = new SizeF(7F, 15F);
        }
    }
}
