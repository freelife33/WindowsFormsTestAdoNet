using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsTestAdoNet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        KitapDAL _kitapDal = new KitapDAL();
        private void Form1_Load(object sender, EventArgs e)
        {
            //dgrvKitalListesi.DataSource = _kitapDal.GetAll();
            dgrvKitalListesi.DataSource = _kitapDal.GridDoldur();
            _kitapDal.Doldur(cmbKitapList);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            _kitapDal.Add(new Kitap
            {
                Adi = txtKitapAdi.Text,
                Yazar = int.Parse(txtYazari.Text),
                Turu = int.Parse(txtTuru.Text),
                Yayinevi = txtYayinEvi.Text,
                BasimYili = txtBasimYili.Text
            });

            dgrvKitalListesi.DataSource = _kitapDal.GetAll();
            MessageBox.Show("Kitap Eklendi");

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            _kitapDal.Update(new Kitap
            {
                Id = int.Parse(lblID.Text),
                Adi = txtKitapAdi.Text,
                Yazar = int.Parse(txtYazari.Text),
                Turu = int.Parse(txtTuru.Text),
                Yayinevi = txtYayinEvi.Text,
                BasimYili = txtBasimYili.Text
            });
            dgrvKitalListesi.DataSource = _kitapDal.GetAll();
            MessageBox.Show("Kitap Güncellendi");
        }

        private void dgrvKitalListesi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblID.Text = dgrvKitalListesi.CurrentRow.Cells[0].Value.ToString();
            txtKitapAdi.Text = dgrvKitalListesi.CurrentRow.Cells[1].Value.ToString();
            txtYazari.Text = dgrvKitalListesi.CurrentRow.Cells[2].Value.ToString();
            txtTuru.Text = dgrvKitalListesi.CurrentRow.Cells[3].Value.ToString();
            txtYayinEvi.Text = dgrvKitalListesi.CurrentRow.Cells[4].Value.ToString();
            txtBasimYili.Text = dgrvKitalListesi.CurrentRow.Cells[5].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(cmbKitapList.SelectedValue.ToString());
        }
    }
}
