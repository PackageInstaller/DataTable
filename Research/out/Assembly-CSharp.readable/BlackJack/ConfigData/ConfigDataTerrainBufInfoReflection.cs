using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTerrainBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTerrainBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhVGVycmFpbkJ1ZkluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpYBChhDb25maWdEYXRhVGVycmFpbkJ1ZkluZm8SCgoCSUQY\r\n            AiABKAUSGwoTTGlmZVBlcmlvZFR1cm5Db3VudBgDIAEoBRI3Cg9Db25maWxj\r\n            R3JpZFR5cGUYBCADKA4yHi5CbGFja0phY2suQ29uZmlnRGF0YS5HcmlkVHlw\r\n            ZRIYChBFdmVudEhhbmRsZXJMaXN0GAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTerrainBufInfo), ConfigDataTerrainBufInfo.Parser, new string[4] { "ID", "LifePeriodTurnCount", "ConfilcGridType", "EventHandlerList" }, null, null, null)
		}));
	}
}
