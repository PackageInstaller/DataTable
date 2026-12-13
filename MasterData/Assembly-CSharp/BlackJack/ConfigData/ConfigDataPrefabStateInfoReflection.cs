using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPrefabStateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPrefabStateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhUHJlZmFiU3RhdGVJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJWChlDb25maWdEYXRhUHJlZmFiU3RhdGVJbmZvEgoKAklE\n            GAIgASgFEg4KBlByZWZhYhgDIAEoCRINCgVTdGF0ZRgEIAEoCRIOCgZJc0xv\n            b3AYBSABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrefabStateInfo), ConfigDataPrefabStateInfo.Parser, new string[4] { "ID", "Prefab", "State", "IsLoop" }, null, null, null)
		}));
	}
}
