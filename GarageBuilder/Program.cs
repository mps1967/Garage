// See https://aka.ms/new-console-template for more information
using Registry;
using System.Diagnostics;

Console.WriteLine("Hello, World!");
string catfile = @"C:\Users\mps\source\repos\Garage\Garage\ExampleData\Application/Garage.json";

Catalog g = new(catfile);
g.LoadIfPossible();
if (g.Dict.Count == 0)
{
    g.Dict["G"] = "100";
}
g.Save();
while (true)
{
    g.LoadIfPossible();
    List<string> keys = g.Dict.Keys.ToList();
    List<string> menu = new(); ;
    foreach (var x in keys)
    {  
        menu.Add($"{x} {g.Get(x)}"); 
    }
    int sel = Menu.Run(menu, ":", out string focus_key);
    if (sel < 0) break;
    if (sel < menu.Count) focus_key = keys[sel];
    string v = g.Dict[focus_key];
    Debug.Assert(int.TryParse(v, out int num));
    string focus = $"{focus_key}: {num}";
    Console.WriteLine($"Focus on {focus}");
    List<string> menu2 = new();
    menu2.Add("Finish");
    string prompt = "Finish or enter NN MM to take NN chunks of MM spots each :";
    int sel2 = Menu.Run(menu2, prompt, out string text2);
    if (sel2 < 0) continue;
    if (sel2 == 0)
    {
        List<string> to_add= new();
        foreach (var kv in g.Dict)
        {
            if (!int.TryParse(kv.Value, out int numv)) continue;
            if (numv < 2) continue;
            for (int j = 0; j < numv; ++j)
            {
                to_add.Add($"{kv.Key}.{j}");
            }
        }
        foreach (var kk in to_add) g.Dict[kk] = "1";
    }
    else
    {
        if (!Menu.SplitSelector(text2, out string k, out string w)) continue;
        if (!int.TryParse(k, out int chunks)) continue;
        if (!int.TryParse(w, out int chunk_size)) continue;
        if (chunks <= 0) continue;
        if (chunk_size <= 0) continue;
        if (chunk_size * chunks > num) continue;
        num -= chunk_size * chunks;
        g.Dict[focus_key] = num.ToString();
        for (int i = 0; i < chunks; ++i)
        {
            g.Dict[$"{focus_key}.{i}"] = chunk_size.ToString();
        }
    }
    g.Save();
}
