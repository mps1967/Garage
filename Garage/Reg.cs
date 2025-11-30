using System;
using System.Collections.Generic;
using System.Text;
using Registry;

namespace Garage
{
    internal class Reg : IRegistry
    {
        public string Root = @"C:\Users\mps\source\repos\Garage\Garage\ExampleData\";
        private Dictionary<string, IBlueprint> reg_ = new();
        public Reg() {}
        public IBlueprint GetBlueprint(string name)
        {
            return reg_[name];
        }

        public string GetDataRoot()
        {
            return Root;
        }
        public void AddBlueprint(IBlueprint blueprint)
        {
            reg_[blueprint.Name] = blueprint;
        }
    }
}
