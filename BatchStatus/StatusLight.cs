using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

public class StatusLight : PictureBox
{
    private bool _isOn = false; // false = red, true = green

    /// <summary>
    /// Gets or sets the current status of the light.
    /// True = ON (green), False = OFF (red)
    /// </summary>
    public bool Status
    {
        get => _isOn;
        set
        {
            _isOn = value;
            this.Invalidate(); // trigger redraw
        }
    }

    /// <summary>
    /// Event triggered when the light is clicked/toggled
    /// </summary>
    public event EventHandler StatusChanged;

    public StatusLight()
    {
        this.Size = new Size(24, 24);
        this.Cursor = Cursors.Hand;

        // Optional: match panel background to hide rectangle
        this.BackColor = Color.White; // or lightPanel.BackColor

        this.Paint += StatusLight_Paint;
        this.Click += StatusLight_Click;
    }

    /// <summary>
    /// Toggle the status on click and raise StatusChanged
    /// </summary>
    private void StatusLight_Click(object sender, EventArgs e)
    {
        // Toggle status
        Status = !Status;

        // Notify parent form
        OnStatusChanged(EventArgs.Empty);
    }

    /// <summary>
    /// Raises the StatusChanged event
    /// </summary>
    protected virtual void OnStatusChanged(EventArgs e)
    {
        StatusChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Draws the light (green/red circle with black border)
    /// </summary>
    private void StatusLight_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Fill ellipse to cover full PictureBox
        var rect = new Rectangle(0, 0, this.Width, this.Height);

        using (var brush = new SolidBrush(Status ? Color.LimeGreen : Color.Red))
            g.FillRectangle(brush, rect);

        using (var pen = new Pen(Color.Black, 2))
            g.DrawRectangle(pen, rect);
    }

    /// <summary>
    /// Helper to set initial status programmatically
    /// </summary>
    public void SetStatus(bool on) => Status = on;
}
