namespace WinFormsExplorer
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            // Call this in the base constructor so all derived forms can use it
            //PositionFormByMonitorCount();
        }

        protected void PositionFormByMonitorCount()
        {
            int monitorCount = Screen.AllScreens.Length;

            if( monitorCount == 1 )
            {
                // Center the form on the single screen
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            else if( monitorCount == 2 )
            {
                // Position at top right of monitor 2 (second monitor)
                Screen secondMonitor = Screen.AllScreens[1];
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(
                    secondMonitor.WorkingArea.Right - this.Width,
                    secondMonitor.WorkingArea.Top
                );
            }
            else if( monitorCount >= 3 )
            {
                // Position at top left of monitor 3 (third monitor)

                Screen temp = Screen.AllScreens.Where(x => x.Bounds.X > 0).First();
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(
                    temp.WorkingArea.Left,
                    temp.WorkingArea.Bottom - this.Height
                );

            }

        }
    }



    public partial class MainForm : BaseForm
    {
        public MainForm()
        {
            InitializeComponent();

            base.PositionFormByMonitorCount();
        }
    }
}
