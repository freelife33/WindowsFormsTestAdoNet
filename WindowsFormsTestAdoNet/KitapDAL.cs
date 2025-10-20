using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsTestAdoNet
{
    public class KitapDAL
    {
        SqlConnection _connection = new SqlConnection(@"server=DESKTOP-16394UD\SQLEXPRESS;Initial Catalog=KutuphaneDB; Integrated Security=True; trusted_connection=true");

        void Connect()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public void Add(Kitap kitap)
        {
            Connect();
            SqlCommand command = new SqlCommand("Insert into Kitaplar values(@Adi,@Yazar,@Turu,@Yayinevi,@BasimYili)", _connection);
            command.Parameters.AddWithValue("@Adi", kitap.Adi);
            command.Parameters.AddWithValue("@Yazar", kitap.Yazar);
            command.Parameters.AddWithValue("@Turu", kitap.Turu);
            command.Parameters.AddWithValue("@Yayinevi", kitap.Yayinevi);
            command.Parameters.AddWithValue("@BasimYili", kitap.BasimYili);
            command.ExecuteNonQuery();
            _connection.Close();

        }
        public void Update(Kitap kitap)
        {
            Connect();
            SqlCommand command = new SqlCommand("Update Kitaplar set Isim=@Adi,YazarId=@Yazar,TurId=@Turu,YayinEvi=@Yayinevi,BasimYili=@BasimYili where Id=@Id", _connection);
            command.Parameters.AddWithValue("@Adi", kitap.Adi);
            command.Parameters.AddWithValue("@Yazar", kitap.Yazar);
            command.Parameters.AddWithValue("@Turu", kitap.Turu);
            command.Parameters.AddWithValue("@Yayinevi", kitap.Yayinevi);
            command.Parameters.AddWithValue("@BasimYili", kitap.BasimYili);
            command.Parameters.AddWithValue("@Id", kitap.Id);
            command.ExecuteNonQuery();
            _connection.Close();
        }
        public List<KitapDTO> GetAll()
        {
            Connect();
            string query = "Select Kitaplar.Id, Kitaplar.Isim, y.YazarAdi, t.TurAdi, Kitaplar.YayinEvi, Kitaplar.BasimYili from Kitaplar inner join Yazarlar y on Kitaplar.YazarId=y.Id inner join Turlar t on Kitaplar.TurId=t.Id";
            SqlCommand command = new SqlCommand(query, _connection);
            SqlDataReader reader = command.ExecuteReader();
            List<KitapDTO> kitaplar = new List<KitapDTO>();
            while (reader.Read())
            {
                KitapDTO kitap = new KitapDTO
                {
                    Id = (int)reader["Id"],
                    Adi = reader["Isim"].ToString(),
                    Yazar = reader["YazarAdi"].ToString(),
                    Tur = reader["TurAdi"].ToString(),
                    Yayinevi = reader["YayinEvi"].ToString(),
                    BasimYili = reader["BasimYili"].ToString()
                };
                kitaplar.Add(kitap);
            }
            reader.Close();
            _connection.Close();
            return kitaplar;
        }

        public DataTable GridDoldur()
        {
            Connect();
            string query = "Select Kitaplar.Id, Kitaplar.Isim, y.YazarAdi, t.TurAdi, Kitaplar.YayinEvi, Kitaplar.BasimYili from Kitaplar inner join Yazarlar y on Kitaplar.YazarId=y.Id inner join Turlar t on Kitaplar.TurId=t.Id";
            SqlDataAdapter adapter = new SqlDataAdapter(query, _connection);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public void Doldur(ComboBox comboBox)
        {
            Connect();
            string query = "Select * from Kitaplar";
            SqlDataAdapter adapter = new SqlDataAdapter(query, _connection);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            comboBox.DataSource = dataTable;
            comboBox.DisplayMember = "Isim";
            comboBox.ValueMember = "Id";
        }
    }
}
