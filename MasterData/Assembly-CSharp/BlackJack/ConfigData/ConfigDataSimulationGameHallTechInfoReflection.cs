using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameHallTechInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameHallTechInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVIYWxsVGVjaEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItcBCiRDb25maWdEYXRhU2ltdWxhdGlv\n            bkdhbWVIYWxsVGVjaEluZm8SCgoCSUQYAiABKAUSDgoGVGVjaElkGAMgASgF\n            Eg0KBUxldmVsGAQgASgFEhUKDUNvbnN1bWVJbkNvbWUYBSABKAUSNwoLRWZm\n            ZWN0SW5mb3MYBiADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5IYWxsVGVj\n            aEluZm8SDAoESWNvbhgHIAEoCRISCgpOYW1lU3RyS2V5GAggASgJEhIKCkRl\n            c2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameHallTechInfo), ConfigDataSimulationGameHallTechInfo.Parser, new string[8] { "ID", "TechId", "Level", "ConsumeInCome", "EffectInfos", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
