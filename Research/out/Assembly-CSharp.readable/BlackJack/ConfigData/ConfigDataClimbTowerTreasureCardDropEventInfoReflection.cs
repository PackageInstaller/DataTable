using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreasureCardDropEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreasureCardDropEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZERyb3BFdmVudElu\r\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpcBCi1Db25maWdEYXRh\r\n            Q2xpbWJUb3dlclRyZWFzdXJlQ2FyZERyb3BFdmVudEluZm8SCgoCSUQYAiAB\r\n            KAUSFAoMUHJvZHVjZUNvdW50GAMgASgFEhgKEFRyZWFzdXJlQ2FyZFBvb2wY\r\n            BCADKAUSGQoRVHJlYXN1cmVDYXJkUmF0aW8YBSADKAUSDwoHSXNDdXJzZRgG\r\n            IAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreasureCardDropEventInfo), ConfigDataClimbTowerTreasureCardDropEventInfo.Parser, new string[5] { "ID", "ProduceCount", "TreasureCardPool", "TreasureCardRatio", "IsCurse" }, null, null, null)
		}));
	}
}
