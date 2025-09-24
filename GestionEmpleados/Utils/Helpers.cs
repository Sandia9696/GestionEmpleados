using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
namespace GestionEmpleados.Utils
{
    public class Helpers
    {
        public enum ToastType { Success, Info, Warning, Error }

        public static class ToastService
        {
            private static readonly Dictionary<Form, List<Form>> _activeToasts = new();

            public static void Show(Form owner, string message, ToastType type = ToastType.Info, int durationMs = 2500)
            {
                if (owner == null || owner.IsDisposed) return;

                var (bg, fg) = Colors(type);
                var toast = new ToastForm(message, bg, fg, owner.Font);

                if (!_activeToasts.ContainsKey(owner)) _activeToasts[owner] = new List<Form>();
                var stack = _activeToasts[owner];

                // Posición (esquina superior derecha del form dueño)
                int margin = 12;
                int x = owner.Bounds.Right - toast.Width - margin;
                int yBase = owner.Bounds.Bottom - toast.Height - margin;
                int y = yBase - (toast.Height + 6) * stack.Count;

                toast.StartPosition = FormStartPosition.Manual;
                toast.Location = new Point(x, y);

                stack.Add(toast);

                // Timers: usa el de WinForms
                var fadeTimer = new System.Windows.Forms.Timer { Interval = 15 };
                var lifeTimer = new System.Windows.Forms.Timer { Interval = durationMs };
                toast.Opacity = 0;

                fadeTimer.Tick += (s, e) =>
                {
                    toast.Opacity += 0.08;
                    if (toast.Opacity >= 0.98)
                    {
                        toast.Opacity = 1;
                        fadeTimer.Stop();
                        lifeTimer.Start();
                    }
                };

                lifeTimer.Tick += (s, e) =>
                {
                    lifeTimer.Stop();
                    var fadeOut = new System.Windows.Forms.Timer { Interval = 15 };
                    fadeOut.Tick += (s2, e2) =>
                    {
                        toast.Opacity -= 0.08;
                        if (toast.Opacity <= 0.02)
                        {
                            fadeOut.Stop();
                            CloseToast(owner, toast);
                        }
                    };
                    fadeOut.Start();
                };

                toast.FormClosed += (s, e) => CloseToast(owner, toast);

                toast.Show(owner);
                fadeTimer.Start();
            }

            private static void CloseToast(Form owner, Form toast)
            {
                if (_activeToasts.TryGetValue(owner, out var stack))
                {
                    int index = stack.IndexOf(toast);
                    if (index >= 0)
                    {
                        int shift = toast.Height + 6;
                        stack.RemoveAt(index);
                        for (int i = index; i < stack.Count; i++)
                        {
                            var t = stack[i];
                            t.Location = new Point(t.Location.X, t.Location.Y - shift);
                        }
                    }
                }
                if (!toast.IsDisposed) toast.Dispose();
            }

            private static (Color bg, Color fg) Colors(ToastType type) => type switch
            {
                ToastType.Success => (Color.FromArgb(30, 132, 73), Color.White),
                ToastType.Info => (Color.FromArgb(36, 113, 163), Color.White),
                ToastType.Warning => (Color.FromArgb(183, 149, 11), Color.White),
                ToastType.Error => (Color.FromArgb(176, 58, 46), Color.White),
                _ => (Color.Black, Color.White)
            };

            // ---- Form derivado para poder usar SetStyle y DoubleBuffered ----
            private sealed class ToastForm : Form
            {
                public ToastForm(string message, Color bg, Color fg, Font baseFont)
                {
                    FormBorderStyle = FormBorderStyle.None;
                    ShowInTaskbar = false;
                    TopMost = true;
                    Size = new Size(320, 56);
                    BackColor = bg;
                    StartPosition = FormStartPosition.Manual;

                    // Habilitar doble buffer y pintar más suave (SetStyle es protected aquí sí se puede)
                    SetStyle(ControlStyles.AllPaintingInWmPaint |
                             ControlStyles.OptimizedDoubleBuffer |
                             ControlStyles.UserPaint, true);
                    DoubleBuffered = true;

                    var lbl = new Label
                    {
                        Text = message,
                        AutoSize = false,
                        Dock = DockStyle.Fill,
                        ForeColor = fg,
                        BackColor = Color.Transparent,
                        Font = new Font(baseFont?.FontFamily ?? FontFamily.GenericSansSerif, 9.5f, FontStyle.Regular),
                        Padding = new Padding(12, 8, 12, 8),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    lbl.Click += (s, e) => Close();

                    Controls.Add(lbl);

                    // Borde sutil
                    Paint += (s, e) =>
                    {
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        using var pen = new Pen(Color.FromArgb(40, Color.Black), 1);
                        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                        e.Graphics.DrawRectangle(pen, rect);
                    };
                }
            }
        }

    }

    public static class FechaHelper
    {
        public static DateTime ParseDdMMyyyy(string s)
        {
            if (!DateTime.TryParseExact(s, "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("es-MX"), DateTimeStyles.None, out var dt))
                throw new FormatException("Formato de fecha inválido (dd/MM/yyyy).");
            return dt;
        }

        public static string ToIso(DateTime dt) => dt.ToString("yyyy-MM-dd");
    }
}
