using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace VendingDesktop
{
    public enum ToastType
    {
        Critical,
        Warning,
        Info
    }

    public class ToastNotification : Form
    {
        private Timer _timer;
        private int _duration;

        public ToastNotification(string message, ToastType type)
        {
            _duration = type == ToastType.Critical ? 10000 :
                       type == ToastType.Warning ? 7000 : 5000;

            InitializeComponent(message, type);
            StartAutoClose();
        }

        private void InitializeComponent(string message, ToastType type)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.ShowInTaskbar = false;

            // Цвета в зависимости от типа
            Color backColor;
            Color accentColor;

            switch (type)
            {
                case ToastType.Critical:
                    backColor = Color.FromArgb(231, 76, 60);
                    accentColor = Color.FromArgb(192, 57, 43);
                    break;
                case ToastType.Warning:
                    backColor = Color.FromArgb(241, 196, 15);
                    accentColor = Color.FromArgb(243, 156, 18);
                    break;
                default:
                    backColor = Color.FromArgb(52, 152, 219);
                    accentColor = Color.FromArgb(41, 128, 185);
                    break;
            }

            this.BackColor = backColor;

            // Вычисляем высоту в зависимости от длины текста
            int textWidth = 380;
            int textHeight = 40;
            using (Graphics g = this.CreateGraphics())
            {
                SizeF size = g.MeasureString(message, new Font("Segoe UI", 10F), textWidth);
                textHeight = Math.Max(40, (int)size.Height + 20);
            }

            int formHeight = Math.Max(60, textHeight + 20);
            this.Size = new Size(430, formHeight);

            // Акцентная полоса слева
            Panel accentPanel = new Panel()
            {
                Size = new Size(6, formHeight),
                Location = new Point(0, 0),
                BackColor = accentColor
            };

            // Только текст, без иконки
            Label lblMessage = new Label()
            {
                Text = message,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                Size = new Size(380, textHeight),
                AutoSize = false
            };

            // Кнопка закрытия
            Button btnClose = new Button()
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size = new Size(30, 30),
                Location = new Point(this.Width - 38, (formHeight - 30) / 2),
                FlatAppearance = { BorderSize = 0 }
            };
            btnClose.Click += (s, e) => Close();

            this.Controls.Add(accentPanel);
            this.Controls.Add(lblMessage);
            this.Controls.Add(btnClose);

            // Позиция в правом нижнем углу
            var screen = Screen.PrimaryScreen.WorkingArea;
            this.Location = new Point(screen.Right - this.Width - 15,
                                       screen.Bottom - this.Height - 15);

            this.Opacity = 0;
        }

        private void StartAutoClose()
        {
            _timer = new Timer();
            _timer.Interval = _duration;
            _timer.Tick += (s, e) =>
            {
                _timer.Stop();
                Close();
            };
            _timer.Start();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            for (int i = 1; i <= 10; i++)
            {
                this.Opacity = i * 0.1;
                await Task.Delay(5);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer?.Stop();
            _timer?.Dispose();
            base.OnFormClosed(e);
        }
    }

    public static class ToastManager
    {
        private static Queue<(string message, ToastType type)> _queue = new Queue<(string, ToastType)>();
        private static bool _isShowing = false;

        public static void Show(string message, ToastType type)
        {
            lock (_queue)
            {
                _queue.Enqueue((message, type));
                ProcessQueue();
            }
        }

        private static async void ProcessQueue()
        {
            if (_isShowing) return;

            lock (_queue)
            {
                if (_queue.Count == 0) return;
                _isShowing = true;
            }

            while (true)
            {
                (string message, ToastType type) item;
                lock (_queue)
                {
                    if (_queue.Count == 0) break;
                    item = _queue.Dequeue();
                }

                var toast = new ToastNotification(item.message, item.type);
                toast.Show();

                while (toast.Visible)
                {
                    await Task.Delay(100);
                }
            }

            _isShowing = false;
        }
    }
}