using System;

namespace ProjetoNetflix
{
    public class MovieRequest
    {
        // O 'id' precisa ser simples para podermos dar um valor fixo a ele
        public string id { get; set; } 
        public string title { get; set; }
        public string year { get; set; }
        public string video { get; set; }
        public string thumb { get; set; }
    }
}