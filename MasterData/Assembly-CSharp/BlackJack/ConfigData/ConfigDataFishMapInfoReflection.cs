using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhRmlzaE1hcEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIooCChVDb25maWdEYXRhRmlzaE1hcEluZm8SCgoCSUQYAiABKAUS\r\n            EAoITWFwV2lkdGgYAyABKAUSEQoJTWFwSGVpZ2h0GAQgASgFEhMKC1JlZnJl\r\n            c2hUaW1lGAUgASgFEkYKE0Zpc2hQb2ludFdlaWdodExpc3QYBiADKAsyKS5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5GaXNoUG9pbnRSYW5kb21JbmZvEk0KGkZp\r\n            c2hQb2ludFNwZWNpYWxXZWlnaHRMaXN0GAcgAygLMikuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuRmlzaFBvaW50UmFuZG9tSW5mbxIUCgxNYXhGaXNoUG9pbnQY\r\n            CCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishMapInfo), ConfigDataFishMapInfo.Parser, new string[7] { "ID", "MapWidth", "MapHeight", "RefreshTime", "FishPointWeightList", "FishPointSpecialWeightList", "MaxFishPoint" }, null, null, null)
		}));
	}
}
