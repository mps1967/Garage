
namespace Registry
{
    public class Catalog
    {
        // Sometimes we'll list all the keys --> sorted.
        public SortedDictionary<string, string> Dict { get; set; }
        public string CatFile { get; set; }

        public Catalog(string catfile)
        {
            Dict = new();
            CatFile = catfile;
        }
        
        public string Get(string k)
        {
            if (!Dict.TryGetValue(k, out string? v)) return "";
            if (v == null) return "";
            return v!;
        }

        public void LoadIfPossible()
        {
            var dict = Dict;
            try { Dict = MustLoad(); }
            catch{ Dict = dict; }
        }
        public SortedDictionary<string, string> MustLoad()
        {
            string text = System.IO.File.ReadAllText(CatFile);
            if (text == null) return new();
            var dict = 
                System
                .Text
                .Json
                .JsonSerializer
                .Deserialize<SortedDictionary<string, string>>(text!);
            if (dict == null) return new();
            return dict!;
        }
        public void Save() { System.IO.File.WriteAllText(CatFile, Json()); }
        
        public string Json()
        {
            return System.Text.Json.JsonSerializer
                .Serialize<SortedDictionary<string, string>>(Dict);
        }
    }
}
