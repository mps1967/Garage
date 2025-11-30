using System;
using System.Collections.Generic;
using System.Text;

namespace Registry
{
    public  interface IRegistry
    {
        IBlueprint GetBlueprint(string name);
        string GetDataRoot();

    }
}
