namespace PersonelTakip.Api.Models
{
    public class Personel
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Departman { get; set; } = string.Empty;
        public string KartNo { get; set; } = string.Empty;
    }
}
