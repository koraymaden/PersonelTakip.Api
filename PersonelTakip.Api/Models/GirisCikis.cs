namespace PersonelTakip.Api.Models
{
    public class GirisCikis
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public DateTime TarihSaat { get; set; }
        public string Durum { get; set; } = string.Empty; // "Giris" veya "Cikis"

        // Navigation property (ilişki için)
        public Personel? Personel { get; set; }
    }
}
