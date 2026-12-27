using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;
using System.Windows.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;

class Pet : Canvas
{
    public static readonly (string Name, Color Color, string Role)[] All = {
        ("Бит", Color.FromRgb(45,200,200), "весёлый робот-помощник, главный"),
        ("Искра", Color.FromRgb(255,185,40), "смелая героиня, против Мрака"),
        ("Мрак", Color.FromRgb(125,85,190), "смешной злодей из мультика"),
        ("Пончик", Color.FromRgb(225,150,90), "ленивый кот"),
        ("Фырк", Color.FromRgb(90,190,100), "маленький дракон"),
        ("Зефир", Color.FromRgb(255,170,200), "добрый призрак") };
    public int Id; public double X, V, Act; public string Mood = "";
    public string Title => All[Id].Name;
    static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(35,35,55));
    readonly Canvas body = new(), eyes = new(), mask = new(), bed = new();
    readonly Path mouth, tears, anger;
    readonly Ellipse footL, footR, hand, pupilL, pupilR;
    int t;

    public Pet(int id, double x)
    {
        Id = id; X = x; V = id % 2 == 0 ? 0.7 : -0.7; Width = 56; Height = 70;
        Cursor = Cursors.Hand;
        var c = All[id].Color;
        var dark = new SolidColorBrush(Color.FromRgb((byte)(c.R*.6), (byte)(c.G*.6), (byte)(c.B*.6)));
        var fill = new RadialGradientBrush { GradientOrigin = new Point(.3,.25), RadiusX = .8, RadiusY = .8 };
        fill.GradientStops.Add(new GradientStop(Colors.White, 0));
        fill.GradientStops.Add(new GradientStop(c, .55));
        fill.GradientStops.Add(new GradientStop(dark.Color, 1.1));

        Oval(this, 6, 62, 44, 8, new SolidColorBrush(Color.FromArgb(70,0,0,0)));
        footL = Oval(this, 12, 57, 14, 9, dark); footR = Oval(this, 30, 57, 14, 9, dark);
        Children.Add(body);

        if (id == 0) { Shape(body, "M28,14 L28,3", null, dark, 3); Oval(body, 23, -3, 10, 10, Brushes.Gold); }
        if (id == 1) Shape(body, "M14,18 Q10,0 24,9 Q28,-8 36,8 Q48,0 42,18 Z", Brushes.OrangeRed);
        if (id == 2) { Shape(body, "M8,30 L-3,61 L20,56 M48,30 L59,61 L36,56", Ink); Shape(body, "M10,22 L8,2 L23,14 Z M46,22 L48,2 L33,14 Z", Ink); }
        if (id == 3) Shape(body, "M7,28 L9,3 L25,15 Z M49,28 L47,3 L31,15 Z", fill, dark, 1.5);
        if (id == 4) { Shape(body, "M8,34 Q-12,20 -4,44 L8,44 Z M48,34 Q68,20 60,44 L48,44 Z", dark); Shape(body, "M16,17 L21,4 L26,15 L31,2 L36,15 L42,6 L42,19 Z", Brushes.Gold); }

        if (id == 5) Shape(body, "M5,36 C5,4 51,4 51,36 L51,62 Q45,54 39,62 Q33,54 28,62 Q22,54 17,62 Q11,54 5,62 Z", fill, dark, 1.5);
        else Shape(body, id == 0 ? "M18,13 H38 Q52,13 52,28 V46 Q52,61 38,61 H18 Q4,61 4,46 V28 Q4,13 18,13 Z"
                                 : "M28,12 C46,12 53,27 52,41 C51,55 42,61 28,61 C14,61 5,55 4,41 C3,27 10,12 28,12 Z", fill, dark, 1.5);
        if (id == 5) footL.Visibility = footR.Visibility = Visibility.Hidden;
        if (id == 0) Shape(body, "M13,24 H43 Q48,24 48,30 V44 Q48,50 43,50 H13 Q8,50 8,44 V30 Q8,24 13,24 Z", new SolidColorBrush(Color.FromArgb(215,255,255,255)));
        Oval(body, 13, 16, 16, 8, new SolidColorBrush(Color.FromArgb(150,255,255,255)));

        Oval(eyes, 14, 27, 12, 15, Brushes.White); Oval(eyes, 30, 27, 12, 15, Brushes.White);
        pupilL = Oval(eyes, 17, 31, 7, 9, Ink); pupilR = Oval(eyes, 33, 31, 7, 9, Ink);
        body.Children.Add(eyes);
        Oval(body, 9, 42, 8, 5, Brushes.LightCoral); Oval(body, 39, 42, 8, 5, Brushes.LightCoral);
        if (id == 3) Shape(body, "M0,40 L13,43 M0,49 L13,46 M56,40 L43,43 M56,49 L43,46", null, Ink, 1);
        mouth = Shape(body, "M22,46 Q28,52 34,46", null, Ink, 2);
        tears = Shape(body, "M18,43 Q13,52 18,53 Q23,52 18,43 M38,43 Q33,52 38,53 Q43,52 38,43", Brushes.DeepSkyBlue);
        anger = Shape(body, "M13,23 L27,29 M43,23 L29,29", null, Ink, 3);
        hand = Oval(body, 47, 32, 13, 13, fill);

        Shape(mask, "M10,29 Q19,24 28,31 Q37,24 46,29 Q48,44 36,42 L28,37 L20,42 Q8,44 10,29 Z", Brushes.MidnightBlue, Brushes.White, 1);
        body.Children.Add(mask);
        Shape(bed, "M-6,50 Q14,42 30,50 T62,49 L62,66 L-6,66 Z", Brushes.CornflowerBlue, Brushes.White, 1.5);
        Shape(bed, "M-9,30 L-9,70 M65,48 L65,70", null, Brushes.SaddleBrown, 5);
        var z = new TextBlock { Text = "z Z z", FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Brushes.RoyalBlue };
        SetLeft(z, 40); SetTop(z, -4); bed.Children.Add(z); Children.Add(bed);

        var name = new Border { Width = 46, CornerRadius = new CornerRadius(6), Background = new SolidColorBrush(Color.FromArgb(200,255,255,255)),
            Child = new TextBlock { Text = Title, FontSize = 9, Foreground = Ink, TextAlignment = TextAlignment.Center } };
        SetLeft(name, 5); SetTop(name, 68); Children.Add(name);
        Face(false);
    }

    static Ellipse Oval(Canvas p, double x, double y, double w, double h, Brush b)
    {
        var e = new Ellipse { Width = w, Height = h, Fill = b };
        SetLeft(e, x); SetTop(e, y); p.Children.Add(e); return e;
    }
    static Path Shape(Canvas p, string data, Brush fill, Brush line = null, double w = 0)
    {
        var s = new Path { Data = Geometry.Parse(data), Fill = fill, Stroke = line, StrokeThickness = w,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
        p.Children.Add(s); return s;
    }
    static void Show(UIElement e, bool on) => e.Visibility = on ? Visibility.Visible : Visibility.Hidden;

    public void Face(bool night)
    {
        t++;
        bool walk = !night && Act <= 0 && !IsMouseOver;
        double step = walk ? Math.Sin(t / 4.0) * 3 : 0;
        SetTop(footL, 57 - Math.Max(0, step)); SetTop(footR, 57 - Math.Max(0, -step));
        SetTop(body, Id == 5 ? Math.Sin(t / 12.0) * 4 - 3 : Math.Abs(step) * -.6);
        eyes.RenderTransform = new ScaleTransform(1, (t + Id * 37) % 110 < 5 ? .1 : 1, 0, 34);
        double look = V > 0 ? 1.5 : -1.5;
        SetLeft(pupilL, 17 + look); SetLeft(pupilR, 33 + look);
        Show(eyes, !night); Show(mask, night); Show(bed, night);
        mouth.Data = Geometry.Parse(night ? "M24,48 Q28,50 32,48" : Mood switch {
            "joy" or "wave" => "M20,45 Q28,58 36,45 Z", "angry" or "cry" => "M22,50 Q28,44 34,50", _ => "M22,46 Q28,52 34,46" });
        Show(tears, !night && Mood == "cry"); Show(anger, !night && Mood == "angry");
        Show(hand, !night && Mood == "wave"); SetTop(hand, 24 + Math.Sin(t / 2.5) * 7);
        body.RenderTransform = new TranslateTransform(!night && Mood == "angry" ? Math.Sin(t * 2.0) * 2 : 0, 0);
    }
}

class PetWindow : Window
{
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    static readonly string Dir = IO("RbxPets");
    static string IO(string n) => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), n);
    string F(string n) => System.IO.Path.Combine(Dir, n);
    readonly Canvas root = new(), sky = new();
    readonly List<Pet> pets = new();
    readonly Random rnd = new();
    readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(40) };
    readonly Border bubble, inputBox;
    readonly TextBlock say = new() { TextWrapping = TextWrapping.Wrap, MaxWidth = 280, FontSize = 14 };
    readonly TextBox input = new() { Width = 240, Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
    Pet target; int tick; bool tWas, wasDesk, recording, music;
    DateTime hideAt;
    WaveInEvent mic; Vosk.VoskRecognizer rec; readonly StringBuilder heard = new();

    bool Night { get { var t = DateTime.Now.TimeOfDay; return t >= new TimeSpan(22,0,0) || t < new TimeSpan(6,46,0); } }
    string Greeting { get {
        var t = DateTime.Now.TimeOfDay;
        if (Night) return "Иди спи, рано ещё…";
        if (t < new TimeSpan(11,51,0)) return "Доброе утро!";
        return t < new TimeSpan(17,21,0) ? "Добрый день!" : "Добрый вечер!"; } }

    static Border Glass(UIElement c) => new() { Child = c, Padding = new Thickness(12,8,12,8), CornerRadius = new CornerRadius(16),
        Background = new LinearGradientBrush(Color.FromArgb(235,255,255,255), Color.FromArgb(200,190,220,255), 90),
        BorderBrush = Brushes.White, BorderThickness = new Thickness(1.5) };

    public PetWindow()
    {
        Directory.CreateDirectory(Dir);
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
        Topmost = true; ShowInTaskbar = false;
        var a = SystemParameters.WorkArea; Left = a.Left; Width = a.Width; Height = 320; Top = a.Bottom - Height;
        Content = root;
        sky.IsHitTestVisible = false; root.Children.Add(sky);
        var road = Glass(null); road.Width = Width - 20; road.Height = 14; road.Opacity = .8;
        var dash = new Line { X2 = a.Width - 60, Stroke = Brushes.SteelBlue, StrokeThickness = 2, StrokeDashArray = new DoubleCollection { 6, 5 }, IsHitTestVisible = false };
        Put(road, 10, Height - 16); Put(dash, 30, Height - 9);
        var gear = Glass(new TextBlock { Text = "⚙" }); gear.Padding = new Thickness(8,2,8,4); gear.Cursor = Cursors.Hand;
        Put(gear, Width - 50, Height - 52);
        gear.MouseLeftButtonUp += (_, _) => Menu();
        road.MouseRightButtonUp += (_, _) => Menu();
        bubble = Glass(say); bubble.Visibility = Visibility.Collapsed; root.Children.Add(bubble);
        inputBox = Glass(input); inputBox.Visibility = Visibility.Collapsed; root.Children.Add(inputBox);
        input.KeyDown += (_, e) => {
            if (e.Key == Key.Escape) inputBox.Visibility = Visibility.Collapsed;
            if (e.Key == Key.Enter && input.Text.Trim() != "") { inputBox.Visibility = Visibility.Collapsed; Ask(target, input.Text); } };
        Load();
        Loaded += (_, _) => { FirstRun(); Speak(pets[0], Greeting); };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (_, _) => Step(); timer.Start();
    }

    void Put(UIElement e, double x, double y) { Canvas.SetLeft(e, x); Canvas.SetTop(e, y); if (!root.Children.Contains(e)) root.Children.Add(e); }

    void Load()
    {
        var ids = File.Exists(F("pets.txt")) ? File.ReadAllText(F("pets.txt")).Split(',').Select(int.Parse).ToList() : new List<int>{0,1,2};
        foreach (var id in ids) AddPet(id);
    }
    void AddPet(int id)
    {
        var p = new Pet(id, 80 + rnd.Next((int)Width - 200)); pets.Add(p); Put(p, p.X, Height - 82);
        p.MouseRightButtonUp += (_, _) => {
            p.Mood = new[]{"joy","angry","cry"}[rnd.Next(3)]; p.Act = 90;
            Speak(p, p.Mood == "joy" ? "Ура, ты со мной!" : p.Mood == "angry" ? "Эй, не тыкай!" : "Ну во-о-от… грустно"); };
    }
    void Menu()
    {
        var m = new ContextMenu();
        for (int i = 0; i < Pet.All.Length; i++)
        {
            int id = i;
            var it = new MenuItem { Header = Pet.All[i].Name, IsCheckable = true, IsChecked = pets.Any(p => p.Id == id) };
            it.Click += (_, _) => {
                var old = pets.FirstOrDefault(p => p.Id == id);
                if (old == null) AddPet(id); else if (pets.Count > 1) { pets.Remove(old); root.Children.Remove(old); }
                File.WriteAllText(F("pets.txt"), string.Join(",", pets.Select(p => p.Id))); };
            m.Items.Add(it);
        }
        var key = new MenuItem { Header = "Ввести ключ DeepSeek" }; key.Click += (_, _) => AskKey(); m.Items.Add(key);
        var exit = new MenuItem { Header = "Выход" }; exit.Click += (_, _) => Close(); m.Items.Add(exit);
        m.IsOpen = true;
    }
    void FirstRun()
    {
        using var run = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        run.SetValue("RbxPets", "\"" + Environment.ProcessPath + "\"");
        if (!File.Exists(F("key.txt"))) AskKey();
    }
    void AskKey()
    {
        var box = new PasswordBox { Margin = new Thickness(10) };
        var ok = new Button { Content = "Сохранить", Margin = new Thickness(10), IsDefault = true };
        var panel = new StackPanel(); panel.Children.Add(box); panel.Children.Add(ok);
        var w = new Window { Title = "API-ключ DeepSeek", Width = 360, Height = 140, Content = panel, Topmost = true, WindowStartupLocation = WindowStartupLocation.CenterScreen };
        ok.Click += (_, _) => { File.WriteAllText(F("key.txt"), box.Password.Trim()); w.Close(); };
        w.ShowDialog();
    }

    void Speak(Pet p, string text)
    {
        target = p; say.Text = p.Title + ": " + text; bubble.Visibility = Visibility.Visible;
        bubble.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(350)));
        hideAt = DateTime.Now.AddSeconds(Math.Min(25, 4 + text.Length / 15));
    }
    async void Ask(Pet p, string q)
    {
        Speak(p, "думаю…");
        try
        {
            var msg = new HttpRequestMessage(HttpMethod.Post, "https://api.deepseek.com/chat/completions");
            msg.Headers.Add("Authorization", "Bearer " + File.ReadAllText(F("key.txt")));
            msg.Content = new StringContent(JsonSerializer.Serialize(new {
                model = "deepseek-v4-flash", max_tokens = 300, thinking = new { type = "disabled" },
                messages = new[] {
                    new { role = "system", content = $"Ты {p.Title}: {Pet.All[p.Id].Role}. Отвечай по-русски, коротко и добро, без взрослых тем." },
                    new { role = "user", content = q } } }), Encoding.UTF8, "application/json");
            var r = await http.SendAsync(msg);
            r.EnsureSuccessStatusCode();
            using var j = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
            Speak(p, j.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString());
        }
        catch { Speak(p, "Не получилось. Проверь интернет и ключ (⚙)."); }
    }

    string ModelPath()
    {
        var path = F("vosk-model-small-ru-0.22");
        if (!File.Exists(F("model.ok")))
        {
            using var s = typeof(PetWindow).Assembly.GetManifestResourceStream("model.zip");
            System.IO.Compression.ZipFile.ExtractToDirectory(s, Dir, true);
            File.WriteAllText(F("model.ok"), "1");
        }
        return path;
    }

    void Voice(bool on)
    {
        try
        {
            if (on)
            {
                rec ??= new Vosk.VoskRecognizer(new Vosk.Model(ModelPath()), 16000);
                heard.Clear();
                mic = new WaveInEvent { WaveFormat = new WaveFormat(16000, 1) };
                mic.DataAvailable += (_, e) => { if (rec.AcceptWaveform(e.Buffer, e.BytesRecorded)) Collect(rec.Result()); };
                mic.StartRecording(); Speak(pets[0], "🎤 слушаю…");
            }
            else if (mic != null)
            {
                mic.StopRecording(); mic.Dispose(); mic = null;
                Collect(rec.FinalResult());
                if (heard.Length > 0) Ask(pets[0], heard.ToString()); else Speak(pets[0], "Я ничего не услышал");
            }
        }
        catch { Speak(pets[0], "Микрофон не работает"); }
    }
    void Collect(string json)
    {
        using var j = JsonDocument.Parse(json);
        var t = j.RootElement.GetProperty("text").GetString();
        if (t != "") heard.Append(t + " ");
    }

    bool MusicPlaying()
    {
        try
        {
            using var e = new MMDeviceEnumerator();
            using var d = e.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            if (d.AudioMeterInformation.MasterPeakValue < 0.01f) return false;
            return Process.GetProcesses().Any(p => p.MainWindowTitle.Contains("YouTube"));
        }
        catch { return false; }
    }

    void Step()
    {
        tick++;
        var cls = new StringBuilder(64); GetClassName(GetForegroundWindow(), cls, 64);
        bool desk = cls.ToString() is "Progman" or "WorkerW";
        if (desk && !wasDesk) foreach (var p in pets) { p.Mood = "wave"; p.Act = 60; }
        wasDesk = desk;
        if (tick % 60 == 0) music = MusicPlaying();

        var hover = pets.FirstOrDefault(p => p.IsMouseOver);
        bool t = GetAsyncKeyState(0x54) < 0, q = GetAsyncKeyState(0x51) < 0;
        if (t && !tWas && !inputBox.IsVisible && (desk || hover != null))
        {
            target = hover ?? pets[0]; input.Text = ""; inputBox.Visibility = Visibility.Visible;
            Put(inputBox, Math.Clamp(target.X - 100, 0, Width - 280), Height - 135);
            Activate();
            Dispatcher.BeginInvoke(() => { input.Clear(); input.Focus(); }, DispatcherPriority.Background);
        }
        tWas = t;
        if (q && !recording && desk) { recording = true; Voice(true); }
        else if (!q && recording) { recording = false; Voice(false); }

        foreach (var p in pets)
        {
            if (music && p.Act <= 0) { p.Mood = "wave"; p.Act = 30; }
            double y = Height - 82;
            if (p.Act > 0)
            {
                p.Act--;
                if (p.Mood is "joy" or "wave") y -= Math.Abs(Math.Sin(tick / 4.0)) * 12;
                if (p.Act <= 0) p.Mood = "";
            }
            else if (!Night && !p.IsMouseOver)
            {
                p.X += p.V;
                if (p.X < 10 || p.X > Width - 120) p.V = -p.V;
            }
            p.Face(Night); Canvas.SetLeft(p, p.X); Canvas.SetTop(p, y);
        }

        if (tick % 900 == 0 && !Night && pets.Count > 1 && !bubble.IsVisible)
        {
            var a = pets[rnd.Next(pets.Count)];
            var b = pets.Where(x => x != a).OrderBy(x => Math.Abs(x.X - a.X)).First();
            bool fight = (a.Id, b.Id) is (1, 2) or (2, 1);
            a.Mood = b.Mood = fight ? "angry" : "joy"; a.Act = b.Act = 120;
            Speak(a, fight ? $"{b.Title}, опять ты?! Я слежу за тобой!" : $"{b.Title}, пойдём погуляем по дорожке?");
        }
        if (bubble.IsVisible && target != null)
        {
            bubble.UpdateLayout();
            Put(bubble, Math.Clamp(target.X - 60, 0, Math.Max(0, Width - bubble.ActualWidth)), Math.Max(0, Height - 90 - bubble.ActualHeight));
            if (DateTime.Now > hideAt && !recording) bubble.Visibility = Visibility.Collapsed;
        }
        Weather();
    }

    void Weather()
    {
        int m = DateTime.Now.Month;
        bool summer = m is >= 6 and <= 8, winter = m is 12 or 1 or 2;
        if (summer && !sky.Children.OfType<TextBlock>().Any(x => (string)x.Tag == "sun"))
        {
            var sun = new TextBlock { Text = "☀", FontSize = 76, Foreground = Brushes.Gold, Tag = "sun",
                Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Orange, BlurRadius = 35, ShadowDepth = 0 } };
            Canvas.SetLeft(sun, Width - 100); sky.Children.Add(sun);
        }
        if ((summer || winter) && tick % 8 == 0 && sky.Children.Count < 40)
        {
            var f = new TextBlock { Text = winter ? "❄" : "🍃", FontSize = 14, Foreground = winter ? Brushes.White : Brushes.ForestGreen };
            Canvas.SetLeft(f, rnd.Next((int)Width)); Canvas.SetTop(f, 0); sky.Children.Add(f);
        }
        foreach (var f in sky.Children.OfType<TextBlock>().Where(x => (string)x.Tag != "sun").ToList())
        {
            double y = Canvas.GetTop(f) + 1.5; Canvas.SetTop(f, y);
            if (y > Height - 30) sky.Children.Remove(f);
        }
    }

}

static class Program
{
    [STAThread]
    static void Main()
    {
        using var once = new System.Threading.Mutex(true, "RbxPetsOnce", out bool first);
        if (!first) return;
        Environment.CurrentDirectory = AppContext.BaseDirectory;
        new Application().Run(new PetWindow());
    }
}
