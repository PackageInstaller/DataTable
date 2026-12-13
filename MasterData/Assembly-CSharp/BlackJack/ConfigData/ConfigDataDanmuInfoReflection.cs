using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDanmuInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDanmuInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChlDb25maWdEYXRhRGFubXVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\n            cm90byI1ChNDb25maWdEYXRhRGFubXVJbmZvEgoKAklEGAIgASgFEhIKCkRl\n            c2NTdHJLZXkYAyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDanmuInfo), ConfigDataDanmuInfo.Parser, new string[2] { "ID", "DescStrKey" }, null, null, null)
		}));
	}
}
