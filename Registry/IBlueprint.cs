using System;
using System.Collections.Generic;
using System.Text;

namespace Registry
{
    public interface IBlueprint
    {
        string Name { get; }
        bool Set(string k, string v);  // deletes if v is null or empty.
        IEnumerable<string> Keys();
        string Get(string k);
        string GetFileNameUnder(string f);
        IBlueprint? FilesUnderBlueprint { get; }
        int NextId();
    }
}
