using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelEventPoolWeightFixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelEventPoolWeightFixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhSG9tZVRyYXZlbEV2ZW50UG9vbFdlaWdodEZpeEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpkBCipDb25maWdEYXRhSG9t\r\n            ZVRyYXZlbEV2ZW50UG9vbFdlaWdodEZpeEluZm8SCgoCSUQYAiABKAUSFQoN\r\n            TGV2ZWxGaXhSYXRpbxgDIAEoBRJICgtUYWdGaXhJbmZvcxgEIAMoCzIzLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkhvbWVUcmF2ZWxDaGFyYWN0ZXJUYWdGaXhJ\r\n            bmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelEventPoolWeightFixInfo), ConfigDataHomeTravelEventPoolWeightFixInfo.Parser, new string[3] { "ID", "LevelFixRatio", "TagFixInfos" }, null, null, null)
		}));
	}
}
