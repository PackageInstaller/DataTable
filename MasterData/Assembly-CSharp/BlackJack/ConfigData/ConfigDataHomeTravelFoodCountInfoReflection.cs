using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelFoodCountInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelFoodCountInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSG9tZVRyYXZlbEZvb2RDb3VudEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIkIKIUNvbmZpZ0RhdGFIb21lVHJhdmVsRm9v\n            ZENvdW50SW5mbxIKCgJJRBgCIAEoBRIRCglGb29kQ291bnQYAyABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelFoodCountInfo), ConfigDataHomeTravelFoodCountInfo.Parser, new string[2] { "ID", "FoodCount" }, null, null, null)
		}));
	}
}
