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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSW50ZWdyYXRpb25BY3Rpdml0eUp1bXAucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIo0CCiFDb25maWdEYXRhSW50ZWdyYXRpb25B\n            Y3Rpdml0eUp1bXASCgoCSUQYAiABKAUSMAoITWFpbkp1bXAYAyADKAsyHi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5KdW1wSW5mbxIyCgpCb3R0b21KdW1wGAQg\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSnVtcEluZm8SDwoHU3RvcmVJ\n            RBgFIAEoBRISCgpQcmVmYWJQYXRoGAYgASgJEjgKDkJhdHRsZVR5cGVMaXN0\n            GAcgAygOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlVHlwZRIXCg9F\n            bnRyeVNtYWxsSW1hZ2UYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataIntegrationActivityJump), ConfigDataIntegrationActivityJump.Parser, new string[7] { "ID", "MainJump", "BottomJump", "StoreID", "PrefabPath", "BattleTypeList", "EntrySmallImage" }, null, null, null)
		}));
	}
}
