// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Reflection;
using Registry;

Console.WriteLine("Hello, World!");
foreach (var a in args) Console.WriteLine(a);
string Root = @"C:\Users\mps\source\repos\Garage\Garage\ExampleData\";
char[] WHITESPACE = [' ', '\t', '\n', '\r'];
string catfile = "";
if  (args.Length > 1)
{
    catfile = args[0];  // yes!
}
else
{
    Console.Write($"Catalog path under {Root}:");
    if (catfile.Length == 0) catfile = SelectFile(Root);
    if (catfile.Length == 0)
    {
        Usage();
        Environment.Exit(1);
    }
}
var cat = new Catalog(catfile);
try 
{
    cat.LoadIfPossible();
}
catch(Exception e)
{
    Console.WriteLine(e.ToString());
}
while (true)
{
    Console.WriteLine($"Catalog {catfile} {cat.Dict.Count} entries.");
    Console.WriteLine("Enter 0 to exit.");
    Console.WriteLine("To add or modify a record enter: +KEY VALUE");
    Console.WriteLine("To delete a record enter -Key");
    Console.WriteLine("Enter L to list all the catalog.");
    Console.WriteLine("Enter S to save.");
    string? sel = Console.ReadLine();
    if (sel == null) continue;
    if (sel.Length == 0) continue;
    switch (sel[0])
    {
        case '0': Environment.Exit(0); continue;
        case '+':
            {
                SetItem(sel.Substring(1), cat);
                continue;
            }
        case '-':
            {
                DelItem(sel.Substring(1), cat);
                continue;
            }
        case 's': goto case 'S';
        case 'S':
            {
                cat.Save();
                continue;
            }
        case 'l': goto case 'L';
        case 'L':
            {
                ListItems(cat);
                continue;
            }
        default: continue;
    }
}

bool KVSplit(string sel, out string k, out string v)
{
    k = "";
    v = "";
    sel = sel.Trim();
    StringSplitOptions opt =
        StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;
    string[] kv = sel.Split(WHITESPACE, opt);
    if (kv.Length == 0) return false;
    Debug.Assert(kv[0].Length > 0);
    k = kv[0];
    Debug.Assert(sel.Substring(0, kv[0].Length) == kv[0]);
    v = sel.Substring(kv[0].Length).Trim();
    return true;
}

string Value(Catalog cat, string k)
{
    if (!cat.Dict.TryGetValue(k, out var v)) return "";
    return v;
}
void SetItem(string sel, Catalog cat)
{
    if (!KVSplit(sel, out string k, out string v)) return;
    string before = Value(cat, k);
    Console.WriteLine($"Before: [{k}]-->[{before}]");  // to make spaces visible if any.
    cat.Dict[k] = v;
    Console.WriteLine($"Now: [{k}]-->[{v}]");  // to make spaces visible if any.
}
void DelItem(string sel, Catalog cat)
{
    if (!KVSplit(sel, out string k, out string v)) return;
    string before = Value(cat, k);
    Console.WriteLine($"Before: [{k}]-->[{before}]");  // to make spaces visible if any.
    cat.Dict.Remove(k);
    string now= Value(cat, k);
    Console.WriteLine($"Now: [{k}]-->[{now}]");  // to make spaces visible if any.
}

void ListItems(Catalog cat)
{
    Console.WriteLine($"{cat.Dict.Count} items");
    foreach (KeyValuePair<string, string> kv in cat.Dict)
    {
        Console.WriteLine($"[{kv.Key}]-->[{kv.Value}]");
    }
}

void Usage()
{
    var argv0 = Assembly.GetExecutingAssembly().Location;
    Console.WriteLine($"Usage {argv0} CATALOG_FILE");
}

string SelectFile(string dir)
{
    FileAttributes fa = File.GetAttributes(dir);
    if ((fa & FileAttributes.Directory) == 0) return dir;
    while (true)
    {
        Console.WriteLine($"Select the file under {dir}:");
        var menu = DirMenu(dir);
        int i;
        Console.WriteLine("0 EXIT");
        for (i = 0; i < menu.Count; ++i)
        {
            Console.WriteLine($"{1 + i} {menu[i]}");
        }
        int add = 1 + menu.Count();
        i = Selection();
        if (i < 0) continue;
        if (i == 0) return "";
        i -= 1;
        if (i == menu.Count)
        {
            string nf = NewFile(dir);
            if (nf.Length == 0) continue;
            return nf;
        }
        if (i > menu.Count) continue;
        return SelectFile(menu[i]);
    }
}

string NewFile(string dir)
{
    Console.Write("New File:");
    string nf = Console.ReadLine() ?? "";
    return Path.Join([dir, nf]);
}
List<string> DirMenu(string dir)
{
    SortedSet<string> entries = new();
    foreach (var f in Directory.GetFileSystemEntries(dir))
    {
        entries.Add(f);
    }
    return entries.ToList();
}

int Selection()
{
    string? r0 = Console.ReadLine();
    if (r0 == null) return -1;
    string r1 = r0!.Trim();
    if (r1.Length == 0) return -1;
    if (int.TryParse(r1, out int r2)) return r2;
    return -1;
}