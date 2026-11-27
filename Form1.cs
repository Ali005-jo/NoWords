using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NoWords
{
    public partial class Form1 : Form
    {
        private static readonly Random _rng= new Random();
        private Timer countdown=new Timer();
        private int secondsLeft = 60;
        private List<int> _bag=new List<int>();
        private int _bagPos = 0;
        private readonly List<MovieItem> _movies = new List<MovieItem>
        {
            new MovieItem("The Dark Knight","https://www.imdb.com/title/tt0468569/"),
            new MovieItem("Fight Club","https://www.imdb.com/title/tt0137523/"),
            new MovieItem("Iron Lung","https://www.imdb.com/title/tt27564844/"),
            new MovieItem("Send Help","https://www.imdb.com/title/tt8036976/"),
            new MovieItem("Home Alone","https://www.imdb.com/title/tt0099785/"),
            new MovieItem("Wake Up Dead Man","https://www.imdb.com/title/tt14364480/"),
            new MovieItem("The Running Man","https://www.imdb.com/title/tt14107334/"),
            new MovieItem("Knives Out","https://www.imdb.com/title/tt8946378/"),
            new MovieItem("The Long Walk","https://www.imdb.com/title/tt10374610/"),
            new MovieItem("His & Hers","https://www.imdb.com/title/tt33035373/"),
            new MovieItem("Game Of Thrones","https://www.imdb.com/title/tt0944947"),
            new MovieItem("Shrinling","https://www.imdb.com/title/tt15677150/"),
            new MovieItem("House Of The Dragon","https://www.imdb.com/title/tt11198330/"),
            new MovieItem("The Walking Dead","https://www.imdb.com/title/tt1520211/"),
            new MovieItem("Dark","https://www.imdb.com/title/tt1520211/"),
            new MovieItem("الدشداش","https://ar.wikipedia.org/wiki/%D8%A7%D9%84%D8%AF%D8%B4%D8%A7%D8%B4_(%D9%81%D9%84%D9%85)"),
            new MovieItem("Finding Nemo","https://www.imdb.com/title/tt0266543/"),
            new MovieItem("أختي وخلفتها ","https://elcinema.com/work/2084031/"),
            new MovieItem("ثانية واحدة ","https://elcinema.com/work/2065401/"),
            new MovieItem("ساعة ونص","https://elcinema.com/work/2050634/"),
            new MovieItem("قلب أمه","https://elcinema.com/work/2051036/"),
            new MovieItem("عاصفة من الدموع","https://elcinema.com/work/1009861/"),
            new MovieItem("الضربة","https://elcinema.com/work/2097349/"),
            new MovieItem("حب أعمى","https://elcinema.com/work/2097309/"),
            new MovieItem("هجرة","https://elcinema.com/work/2096533/"),
            new MovieItem("سفاح التاكسي","https://elcinema.com/work/2096116/"),
            new MovieItem("حبتين","https://elcinema.com/work/2093054/"),
            new MovieItem("الأمنيات السبعة","https://elcinema.com/work/2092391/"),
            new MovieItem("المحاكمة","https://elcinema.com/work/2092169/"),
            new MovieItem("واي فاي 5","https://elcinema.com/work/2091847/"),
            new MovieItem("يلا بابا!","https://elcinema.com/work/2096383/"),
            new MovieItem("صيفي","https://elcinema.com/work/2090088/"),
            new MovieItem("إطلاق","https://elcinema.com/work/2087317/"),
            new MovieItem("سقف الوالد","https://elcinema.com/work/2084552/"),
            new MovieItem("أحلام العصر","https://elcinema.com/work/2084528/"),
            new MovieItem("الورشة","https://elcinema.com/work/2096596/"),
            new MovieItem("The Angry Birds","https://elcinema.com/work/2098170/"),
            new MovieItem("Sniper: The Last Stand","https://elcinema.com/work/2092322/"),
            new MovieItem("Snow White","https://elcinema.com/work/2088256/"),
            new MovieItem("Deadpool","https://www.imdb.com/title/tt1431045/"),
            new MovieItem("The Breakfast Club","https://www.imdb.com/title/tt0088847/"),
            new MovieItem("Steal","https://www.imdb.com/title/tt32499731/"),
            new MovieItem("The Wire","https://www.imdb.com/title/tt0306414/"),
            new MovieItem("Hunter x Hunter","https://www.imdb.com/title/tt2098220/"),
            new MovieItem("Friends","https://www.imdb.com/title/tt0108778/"),

        };
        private MovieItem _currentMovie;
        public Form1()
        {
            InitializeComponent();
            countdown.Interval=1000;
            countdown.Tick += CountdownTimer_Tick;
            label2.Text = "60";
        }
        private void CountdownTimer_Tick(object sender,EventArgs e)
        {
            secondsLeft--;
            label2.Text = secondsLeft.ToString();
            if(secondsLeft <= 0)
            {
                countdown.Stop();
                label2.Text = "0";
                MessageBox.Show("time is up");
            }
        }
        private void RefillAndShuffle()
        {
            _bag.Clear();
            for (int i = 0; i < _movies.Count; i++)
                _bag.Add(i);

            for(int i=_bag.Count-1; i>0; i--)
            {
                int j = _rng.Next(i + 1);
                int tmp = _bag[i];
                _bag[i] = _bag[j];
                _bag[j] = tmp;  
                    
            }
            _bagPos = 0;
         }
       private MovieItem GetNextMovie()
        {
            if (_movies.Count == 0)
                throw new InvalidOperationException("no movies loaded");
            if (_bag.Count != _movies.Count || _bagPos >= _bag.Count)
            RefillAndShuffle();

            int index = _bag[_bagPos];
            _bagPos++;
            return _movies[index];
            
        }
private void button1_Click(object sender, EventArgs e)
        {
            if (_currentMovie != null) 
            {
                label1.Text = _currentMovie.Title;
            }
            tabControl1.SelectedIndex = 1;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            _currentMovie = GetNextMovie();

            label1.Text = _currentMovie.Title;

            if(pictureBox1.Image!= null)
                pictureBox1.Image.Dispose();

            pictureBox1.Image=GenerateQrBitmap(_currentMovie.QRvalue);

            

        }
        private Bitmap GenerateQrBitmap(string text)
        {
            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q)) 
            using (var qr=new QRCode(data))
            {
                return qr.GetGraphic(10);
            }


        }
        class MovieItem
        {
            public string Title { get; set; }
            public string QRvalue { get; set; }

            public MovieItem(string title, string qrValue)
            {
                Title = title;
                QRvalue = qrValue;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            countdown.Stop();
            secondsLeft = 60;
            label2.Text = "60";
            countdown.Start();
        }
    }
    }

