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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVIYWxsVGVjaEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItcBCiRDb25maWdEYXRhU2ltdWxhdGlv\r\n            bkdhbWVIYWxsVGVjaEluZm8SCgoCSUQYAiABKAUSDgoGVGVjaElkGAMgASgF\r\n            Eg0KBUxldmVsGAQgASgFEhUKDUNvbnN1bWVJbkNvbWUYBSABKAUSNwoLRWZm\r\n            ZWN0SW5mb3MYBiADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5IYWxsVGVj\r\n            aEluZm8SDAoESWNvbhgHIAEoCRISCgpOYW1lU3RyS2V5GAggASgJEhIKCkRl\r\n            c2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameHallTechInfo), ConfigDataSimulationGameHallTechInfo.Parser, new string[8] { "ID", "TechId", "Level", "ConsumeInCome", "EffectInfos", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
