using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YilanOyunu
{
    public partial class Form1 : Form
    {
        SqlConnection lokalBaglanti = new SqlConnection("Server=DESKTOP-LKTN91M;Database=snake_game;Trusted_Connection=True;");
        private string aktifKullaniciAdi;
        public Form1(string Kullanici_adi)
        {
            InitializeComponent();
            this.aktifKullaniciAdi = Kullanici_adi;

        }

        public Form1()
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ListView Ayarları
            skorTablosu.View = View.Details;
            skorTablosu.Columns.Add("Kullanıcı Adı", 80);
            skorTablosu.Columns.Add("Tarih", 100);
            skorTablosu.Columns.Add("Skor", 100);
        }

        Panel parca;
        Panel elma = new Panel();
        List<Panel> Yilan = new List<Panel>();

        string yon = "sağ";
        private SqlConnection baglanti = new SqlConnection("Server=DESKTOP-LKTN91M;Database=snake_game;Trusted_Connection=True;");
        private object skor_tablosu;
        

       

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            skorTablosu.Visible = false;
            skor_btn.Visible = false;
            restart_btn.Visible = false;
            label2.Text = "0";
            paneliTemizle();

            parca = new Panel();
            parca.Location = new Point(200, 200);
            parca.Size = new Size(20, 20);
            parca.BackColor = Color.Gray;
            Yilan.Add(parca);
            panel1.Controls.Add(Yilan[0]);

            timer1.Start();
            elmaOlustur();




        }
        void carpismaKontrol()
        {
            for (int i = 2; i < Yilan.Count; i++)
            {
                if (Yilan[0].Location == Yilan[i].Location)
                {
                    label4.Visible = true;
                    label4.Text = "KAYBETTİNİZ!";
                    timer1.Stop();
                    restart_btn.Visible = true;
                    skor_btn.Visible=true;

                }

            }
        }

        void paneliTemizle()
        {
            panel1.Controls.Clear();
            Yilan.Clear();
            label4.Visible = false;
            restart_btn.Visible =true;
            skor_btn.Visible = true;
            KaydetSkoru("Kullanıcı Adı",int.Parse(label2.Text));

        }

        //private void KaydetSkoru(string v, Label label1)
        //{
        //    throw new NotImplementedException();
        //}

        void puanKontrol()
        {
            int puan = int.Parse(label2.Text);
            if (puan > 700)
            {
                label4.Text = "KAZANDINIZ!!!";
                label4.Visible = true;
                timer1.Stop();
                restart_btn.Visible= true;
                skor_btn.Visible=true;
            }
            
        }
        private void KaydetSkoru(string kullaniciAdi, int yeniSkor)
        {
            SqlConnection baglanti = new SqlConnection("Server=DESKTOP-LKTN91M;Database=snake_game;Trusted_Connection=True;");
            // Bağlantıyı aç
            baglanti.Open();

            // Mevcut skoru kontrol et
            string kontrolSorgusu = "SELECT ToplananSkor FROM Skorlar WHERE KullaniciAdi = @kullaniciAdi";
            SqlCommand kontrolKomut = new SqlCommand(kontrolSorgusu, baglanti);
            kontrolKomut.Parameters.AddWithValue("@kullaniciAdi", aktifKullaniciAdi);

            object mevcutSkorObj = kontrolKomut.ExecuteScalar(); // Kullanıcı skoru varsa döner, yoksa null döner
            kontrolKomut.Dispose(); // Komut nesnesini serbest bırak

            if (mevcutSkorObj != null) // Kullanıcının bir skoru varsa
            {
                int mevcutSkor = Convert.ToInt32(mevcutSkorObj);

                if (yeniSkor > mevcutSkor) // Yeni skor daha yüksekse
                {
                    // Eski skoru güncelle
                    string guncelleSorgusu = "UPDATE Skorlar SET ToplananSkor = @yeniSkor, TamamlanmaTarihi = @skorTarihi WHERE KullaniciAdi = @kullaniciAdi";
                    SqlCommand guncelleKomut = new SqlCommand(guncelleSorgusu, baglanti);
                    guncelleKomut.Parameters.AddWithValue("@yeniSkor", yeniSkor);
                    guncelleKomut.Parameters.AddWithValue("@skorTarihi", DateTime.Now);
                    guncelleKomut.Parameters.AddWithValue("@kullaniciAdi", aktifKullaniciAdi);
                    guncelleKomut.ExecuteNonQuery();
                    guncelleKomut.Dispose(); // Komut nesnesini serbest bırak
                }
            }
            else // Kullanıcının bir skoru yoksa
            {
                // Yeni skoru ekle
                string ekleSorgusu = "INSERT INTO Skorlar (KullaniciAdi, ToplananSkor, TamamlanmaTarihi) VALUES (@kullaniciAdi, @yeniSkor, @skorTarihi)";
                SqlCommand ekleKomut = new SqlCommand(ekleSorgusu, baglanti);
                ekleKomut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                ekleKomut.Parameters.AddWithValue("@yeniSkor", yeniSkor);
                ekleKomut.Parameters.AddWithValue("@skorTarihi", DateTime.Now);
                ekleKomut.ExecuteNonQuery();
                ekleKomut.Dispose(); // Komut nesnesini serbest bırak
            }

            // Bağlantıyı kapat
            baglanti.Close();
            baglanti.Dispose(); // Bağlantı nesnesini serbest bırak
        }
        private void SkorlariGetir()
        {
            // Bağlantıyı aç
            if (this.baglanti.State != ConnectionState.Open)
            {
                baglanti.Open();
            }

            string sorgu = "SELECT KullaniciAdi, TamamlanmaTarihi, ToplananSkor FROM Skorlar ORDER BY ToplananSkor DESC";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);

            SqlDataReader reader = komut.ExecuteReader();

            // ListView temizlenir
            skorTablosu.Items.Clear();

            // Veritabanındaki her kayıt için ListView'e veri eklenir
            while (reader.Read())
            {
                string tarih = reader["TamamlanmaTarihi"] != DBNull.Value
                    ? Convert.ToDateTime(reader["TamamlanmaTarihi"]).ToString("dd/MM/yyyy HH:mm")
                    : "Tarih Yok";

                ListViewItem item = new ListViewItem(reader["KullaniciAdi"].ToString());
                item.SubItems.Add(tarih); // Skor tarihi
                item.SubItems.Add(reader["ToplananSkor"].ToString()); // Skor
                skorTablosu.Items.Add(item);
            }

            reader.Close();
            baglanti.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int locX = Yilan[0].Location.X;
            int locY = Yilan[0].Location.Y;

            elmaYenmesi();
            hareket();
            carpismaKontrol();
            puanKontrol();



            if (yon == "sağ")
            {
                if (locX < 580)
                    locX += 20;
                else
                    locX = 0;
            }
            if (yon == "sol")
            {
                if (locX > 0)
                    locX -= 20;
                else
                    locX = 580;
            }
            if (yon == "aşağı")
            {
                if (locY < 580)
                    locY += 20;
                else
                    locY = 0;
            }
            if (yon == "yukarı")
            {
                if (locY > 0)
                    locY -= 20;
                else
                    locY = 580;
            }

            Yilan[0].Location = new Point(locX, locY);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyCode == Keys.Right && yon != "sol")
                yon = "sağ";
            if (e.KeyCode == Keys.Left && yon != "sağ")
                yon = "sol";
            if (e.KeyCode == Keys.Up && yon != "aşağı")
                yon = "yukarı";
            if (e.KeyCode == Keys.Down && yon != "yukarı")
                yon = "aşağı";
        }

        void elmaOlustur()
        {
            Random rnd = new Random();
            int elmaX, elmaY;
            elmaX = rnd.Next(500);
            elmaY = rnd.Next(500);

            elmaX -= elmaX % 20;
            elmaY -= elmaY % 20;

            elma.Size = new Size(20, 20);

            elma.BackColor = Color.Red;
            elma.Location = new Point(elmaX, elmaY);
            panel1.Controls.Add(elma);
        }

        void elmaYenmesi()
        {
            int puan = int.Parse(label2.Text);
            if (Yilan[0].Location == elma.Location)
            {
                panel1.Controls.Remove(elma);
                puan += 50;
                label2.Text = puan.ToString();

                elmaOlustur();
                parcaEkle();
            }
        }

        void parcaEkle()
        {
            Panel ekParca = new Panel();
            ekParca.Size = new Size(20, 20);
            ekParca.BackColor = Color.Gray;
            Yilan.Add(ekParca);
            panel1.Controls.Add(ekParca);

        }

        void hareket()
        {
            for (int i = Yilan.Count - 1; i > 0; i--)
                Yilan[i].Location = Yilan[i - 1].Location;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void SkorTablosu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void skor_btn_Click(object sender, EventArgs e)
        {
            skorTablosu.Visible = true;
            SkorlariGetir();
        }

        private void restart_btn_Click(object sender, EventArgs e)
        {
            label2.Text ="0";
            label1.Text = "score:" + label2;
            skorTablosu.Visible = false;
            restart_btn.Visible = false;
            skor_btn.Visible = false;



        }
    }
}
