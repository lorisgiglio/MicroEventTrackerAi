namespace Domain
{
    public class Event
    {
        public string Id { get; set; }
        public string Categoria { get; set; }
        public string Titolo { get; set; }
        public string Citta { get; set; }
        public string Indirizzo { get; set; }
        public string Luogo { get; set; }
        public DateTime? Data { get; set; }
        public string LinkImg { get; set; }
        public string LinkTitolo { get; set; }
        public string Orario { get; set; }
    }
}
