using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorGenderInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorGenderInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhQWN0b3JHZW5kZXJJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJNChlDb25maWdEYXRhQWN0b3JHZW5kZXJJbmZvEgoKAklE\n            GAIgASgFEhAKCEljb25QYXRoGAMgASgJEhIKCk5hbWVTdHJLZXkYBCABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorGenderInfo), ConfigDataActorGenderInfo.Parser, new string[3] { "ID", "IconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
