using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeBuildingPlantLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeBuildingPlantLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSG9tZUJ1aWxkaW5nUGxhbnRMZXZlbEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvImAKJENvbmZpZ0RhdGFIb21lQnVpbGRp\r\n            bmdQbGFudExldmVsSW5mbxIKCgJJRBgCIAEoBRIXCg9VbmxvY2tMYW5kQ291\r\n            bnQYAyABKAUSEwoLVW5sb2NrU2VlZHMYBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeBuildingPlantLevelInfo), ConfigDataHomeBuildingPlantLevelInfo.Parser, new string[3] { "ID", "UnlockLandCount", "UnlockSeeds" }, null, null, null)
		}));
	}
}
