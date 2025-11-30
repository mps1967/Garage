// See https://aka.ms/new-console-template for more information
using Registry;
using Garage;

Console.WriteLine("Hello, World!");

Reg reg = new Reg();
Blueprint vp = new Blueprint(reg, "VehicleProperties");
Blueprint bm = new Blueprint(reg, "BrandModel");
Blueprint vt = new Blueprint(reg, "VehicleTypes");
bm.FilesUnderBlueprint = vp;
vt.FilesUnderBlueprint = vp;
reg.AddBlueprint(vp);
reg.AddBlueprint(bm);
reg.AddBlueprint(vt);
VehicleBuilder vb = new(reg);
vb.Build();

