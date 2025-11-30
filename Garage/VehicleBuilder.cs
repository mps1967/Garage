using Registry;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Enumeration;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
namespace Garage
{
    internal class VehicleBuilder(IRegistry ir)
    {
        static readonly char[] WHITESPACE = [' ', '\t', '\n', '\r'];
        static readonly StringSplitOptions SPLITOPT =
        StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;

        public IRegistry IR { get; set; } = ir;

        public Catalog? Vehicle { get; set; } = null;

        private IBlueprint vehprops_ = ir.GetBlueprint("VehicleProperties");
        private IBlueprint vehtypes_ = ir.GetBlueprint("VehicleTypes");
        private IBlueprint brands_ = ir.GetBlueprint("BrandModel");
        private bool ready_ = false;

        public void Build()
        {
            Vehicle = null;
            ready_ = false;
            try
            {
                while (!ready_)
                {
                    Build_();
                }
            }
            catch (Exception e)
            {
                Vehicle = null;
            }
        }
        private void Build_()
        {
            List<string> templates = vehtypes_.Keys().ToList();
            int generic_types = templates.Count;
            templates.AddRange(brands_.Keys());
            PrintVehicle();
            while (!HasVehicle())
            {
                int sel = Menu(templates, "Select Template or search:", out string text);
                if (sel < 0) return;
                if (sel < generic_types) { LoadVehType(templates[sel]); }
                else if (sel < templates.Count) { LoadBrandModel(templates[sel]); }
                else { LoadSearchedVehicle(text); }
            }
            List<string> save_choices = new();
            PrintVehicle();
            save_choices.Add("Refine");  // 0
            save_choices.Add("Save as vehicle type"); // 1
            save_choices.Add("Save as Brand/Model");  // 2
            save_choices.Add("Register/Update");  // 3
            string prompt = "Select or write ABANDON to abandon :";
            int sel2 = Menu(save_choices, prompt, out string text2);
            switch (sel2)
            {
                case 0:
                    Refine();
                    break;
                case 1:
                    if (SaveType()) ready_ = true;
                    break;
                case 2:
                    if (SaveBrand()) ready_ = true; 
                    break;
                case 3:
                    if (Register()) ready_ = true;
                    break;
                default:
                    if (text2 != "ABANDON") break;
                    Vehicle = null;
                    return;
            }
        }
        private static int Menu(List<string> num_menu, string prompt, out string text)
        {
            text = "";
            for (int i = 0; i < num_menu.Count; ++i)
            {
                Console.WriteLine($"{i}. {num_menu[i]}");
            }
            Console.WriteLine();
            Console.Write(prompt);
            string sel = Console.ReadLine() ?? "";
            text = sel;
            sel = sel.Trim();
            if (sel.Length == 0) return -1;
            if (int.TryParse(sel, out int num))
            {
                if (num >= 0 && num < num_menu.Count) return num;
            }
            return num_menu.Count;
        }

        public bool HasVehicle()
        {
            if (Vehicle == null) return false;
            if (Vehicle!.Dict.Count == 0) return false;
            return true;
        }
        private void PrintVehicle()
        {
            if (!HasVehicle())
            {
                Console.WriteLine("<undefined vehicle>");
                return;
            }
            foreach (KeyValuePair<string, string> kv in Vehicle!.Dict)
            {
                Console.WriteLine($"{kv.Key}: {kv.Value}");
            }
        }
       private void LoadVehType(string vehType)
        {
            string catfile = vehtypes_.GetFileNameUnder(vehType);
            if (Vehicle == null) Vehicle = new(catfile);
            Vehicle!.Load();
            Vehicle.Dict["DeclaredType"] = vehType;
        }
        private void LoadBrandModel(string bm)
        {
            string[] parts = bm.Split(WHITESPACE, SPLITOPT);
            string fn = string.Join("@", parts);
            string catfile = brands_.GetFileNameUnder(fn);
            if (catfile == null) return;
            if (Vehicle == null) Vehicle = new(catfile);
            Vehicle!.Load();
            Vehicle.Dict["BrandModel"] = bm;
        }
        private void LoadSearchedVehicle(string sstr)
        {
            Console.WriteLine("Not yet implemented LoadSearchedVehicle");
        }
        private bool SaveType()
        {
            if (Vehicle != null) return false;
            string vehtype = Vehicle!.Dict["DeclaredType"];
            if (vehtype == null) return false;
            if (vehtype.Length == 0) return false;
            string? catfile = vehtypes_.GetFileNameUnder(vehtype);
            if (catfile == null) return false;
            if (catfile.Length == 0) return false;
            Vehicle.CatFile = catfile;
            Vehicle.Save();
            return true;
        }
        private bool SaveBrand()
        {
            if (Vehicle == null) return false;
            string? bm = Vehicle.Dict["BrandModel"];
            if (bm == null) return false;
            if (bm!.Length == 0) return false;
            string[] parts = bm.Split(WHITESPACE, SPLITOPT);
            string fn = string.Join("@", parts);
            string catfile = brands_.GetFileNameUnder(fn);
            if (catfile == null) return false;
            Vehicle.CatFile = catfile;
            Vehicle.Save();
            return true;
        }

        private void Refine()
        {
            if (Vehicle == null) return;
            while (true)
            {
                List<string> menu = new();
                foreach (KeyValuePair<string, string> kv in Vehicle!.Dict)
                {
                    menu.Add($"{kv.Key} {kv.Value}");
                }
                foreach (string kk in vehprops_.Keys())
                {
                    if (Vehicle.Dict.ContainsKey(kk)) continue;
                    menu.Add(kk);
                }
                string prompt = "Select or Write property to add: ";
                int sel = Menu(menu, prompt, out string text);
                if (sel < 0) return;
                if (sel < menu.Count) text = menu[sel];
                string[] parts = text.Split(WHITESPACE, SPLITOPT);
                if (parts.Length == 0) return;
                string k = parts[0];
                string v = string.Join(" ", parts[1..^0]);  // screetching syntax!!!
                List<string> empty = new();
                sel = Menu(empty, $"Value for {k} [{v}]:", out string text2);
                if (sel < 0) return;
                Vehicle.Dict[k] = text2;
            }
        }
        bool Register() { return false; }
    }
}