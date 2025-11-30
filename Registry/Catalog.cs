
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
        public void Load()
        {
            string text = System.IO.File.ReadAllText(CatFile);
            if (text == null) throw new FileLoadException(CatFile);
            SortedDictionary<string, string> dict =
                System
                .Text
                .Json
                .JsonSerializer
                .Deserialize<SortedDictionary<string, string>>(text!);
            if (dict == null) throw new FileLoadException(CatFile);
            if (dict.Count == 0) throw new FileLoadException(CatFile);
            Dict = dict;
        }
        public void Save() { System.IO.File.WriteAllText(CatFile, Json()); }
        
        public string Json()
        {
            return System.Text.Json.JsonSerializer
                .Serialize<SortedDictionary<string, string>>(Dict);
        }
    }
}
