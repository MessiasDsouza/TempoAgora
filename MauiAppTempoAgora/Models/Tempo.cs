namespace MauiAppTempoAgora.Models
{
    public class Tempo
    {
        public double? lon { get; set; }
        public double? lat { get; set; }
        public double? temp_min { get; set; }
        public double? temp_max { get; set; }
        public int? visibility { get; set; } //  visibilidade (visibility)
        public double? speed { get; set; } //A velocidade do vento (speed)
        public string? main { get; set; }
        public string? description { get; set; }// A descrição textual do clima (description)
        public string? sunrise { get; set; }
        public string? sunset { get; set; }
    }