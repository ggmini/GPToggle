using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.ServiceProcess;

namespace GPToggle
{
  public partial class MainWindow : Form
  {
    ServiceController sc;

    public MainWindow()
    {
      InitializeComponent();

      
      
      try
      {
        sc = new ServiceController("PanGPS");
        if (sc.CanStop){}
        statusTimer = new Timer();
        statusTimer.Tick += new EventHandler(getStatus);
        statusTimer.Interval = 500;
        statusTimer.Start();
      }
      catch (InvalidOperationException e)
      {
        MessageBox.Show("PanGPS service not found!\nAre you sure GlobalProtect is installed?", "PanGPS not found",
          MessageBoxButtons.OK, MessageBoxIcon.Error);
        StatusLabel.Text = "PanGPS not found...";
        StopButton.Enabled = false;
        StartButton.Enabled = false;

      }


      
    }

    private void StartButton_Click(object sender, EventArgs e)
    {
      sc.Start();
    }

    private void StopButton_Click(object sender, EventArgs e)
    {
      sc.Stop();
    }

    Timer statusTimer;

    void getStatus(object sender, EventArgs args)
    {
      sc = new ServiceController("PanGPS");
      switch (sc.Status)
      {
        case ServiceControllerStatus.Running:
          StatusLabel.Text = "PanGPS running...";
          StartButton.Enabled = false;
          StopButton.Enabled = true;
          break;
        case ServiceControllerStatus.Stopped:
          StatusLabel.Text = "PanGPS not running...";
          StartButton.Enabled = true;
          StopButton.Enabled = false;
          break;
        case ServiceControllerStatus.Paused:
          StatusLabel.Text = "PanGPS paused...";
          StartButton.Enabled = false;
          StopButton.Enabled = true;
          break;
        case ServiceControllerStatus.StopPending:
          StatusLabel.Text = "Stopping...";
          StartButton.Enabled = false;
          StopButton.Enabled = false;
          break;
        case ServiceControllerStatus.StartPending:
          StatusLabel.Text = "Starting...";
          StartButton.Enabled = false;
          StopButton.Enabled = false;
          break;
        default:
          StatusLabel.Text = "Status Changing...";
          StartButton.Enabled = false;
          StopButton.Enabled = false;
          break;
      }
    }
  }
}
