using System.Diagnostics;
using IranGeoExtractor;

// downloaded from https://amar.org.ir/
using Tools tools = new("je_fehrest_taghsimat_keshvari_1403-14040511130033.xlsx");
await tools.Export();
