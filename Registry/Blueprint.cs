using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Text;

namespace Registry
{
    public  class Blueprint: IBlueprint 
    {
        public string Name { get; private set; }
        public IBlueprint? FilesUnderBlueprint { get; set; } = null;
        private string catfile_;
        private string id_file_;
        private Catalog cat_;
        private IRegistry ir_;
        private int id_;
        public Blueprint(IRegistry ir, string name) 
        {
            Name = name;
            ir_ = ir;
            catfile_ = Path.Join([ir.GetDataRoot(), "Application", name + ".json"]);
            id_file_ = Path.Join([ir.GetDataRoot(), "Application", name + ".txt"]);
            cat_ = new(catfile_);
            cat_.LoadIfPossible();
            id_ = NextId();
        }
        public string Get(string k)
        {
            return cat_.Get(k);
        }

        public bool Set(string k, string v)
        {
            v = v ?? "";
            if (v.Length == 0)
            {
                cat_.Dict.Remove(k);
            }
            else
            {
                cat_.Dict[k] = v;
            }
            cat_.Save();
            return true;
        }

        public string GetFileNameUnder(string f)
        {
            return Path.Join([ir_.GetDataRoot(), Name, f + ".json"]);
        }

        private void WriteId(int id)
        {
            string s = id.ToString();
            try
            {
                System.IO.File.WriteAllText(id_file_, s);
            }
            catch (Exception){}
        }
        public int NextId() 
            // We need to not reissue an already issued Id even if we lose the
            // id file.
        {
            DateTime Y2025 = new DateTime(2025, 1, 1);
            DateTime now = DateTime.Now;
            TimeSpan ts = new TimeSpan(now.Ticks - Y2025.Ticks);
            int id = ts.Seconds;
            try
            {
                string s = System.IO.File.ReadAllText(id_file_);
                if (null == s) return ++id;
                s = s.Trim();
                if (!int.TryParse(s, out int n)) return ts.Seconds;
                List<int> l = [id, n];
                id = l.Max();
                return ++id;
            }
            catch (Exception)
            {
                return ++id;
            }
            finally
            {
                WriteId(id);
            }
        }
        public IEnumerable<string> Keys()
        {
            return cat_.Dict.Keys;
        }
    }
}
