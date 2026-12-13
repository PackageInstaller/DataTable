using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataIntegrationActivityJumpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataIntegrationActivityJumpReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSW50ZWdyYXRpb25BY3Rpdml0eUp1bXAucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIo0CCiFDb25maWdEYXRhSW50ZWdyYXRpb25B\r\n            Y3Rpdml0eUp1bXASCgoCSUQYAiABKAUSMAoITWFpbkp1bXAYAyADKAsyHi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5KdW1wSW5mbxIyCgpCb3R0b21KdW1wGAQg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSnVtcEluZm8SDwoHU3RvcmVJ\r\n            RBgFIAEoBRISCgpQcmVmYWJQYXRoGAYgASgJEjgKDkJhdHRsZVR5cGVMaXN0\r\n            GAcgAygOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlVHlwZRIXCg9F\r\n            bnRyeVNtYWxsSW1hZ2UYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataIntegrationActivityJump), ConfigDataIntegrationActivityJump.Parser, new string[7] { "ID", "MainJump", "BottomJump", "StoreID", "PrefabPath", "BattleTypeList", "EntrySmallImage" }, null, null, null)
		}));
	}
}
