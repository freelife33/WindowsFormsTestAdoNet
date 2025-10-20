using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsTestAdoNet
{
    public class Kitap
    {
        public int Id { get; set; }
        public string Adi { get; set; }
        public int Yazar { get; set; }
        public int Turu { get; set; }
        public string Yayinevi { get; set; }
        public string BasimYili { get; set; }
    }
}