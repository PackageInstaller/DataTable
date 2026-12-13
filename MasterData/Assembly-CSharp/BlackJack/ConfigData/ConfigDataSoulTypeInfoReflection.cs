using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhU291bFR5cGVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byJsChZDb25maWdEYXRhU291bFR5cGVJbmZvEgoKAklEGAIgASgF\r\n            EjEKBFR5cGUYAyABKA4yIy5CbGFja0phY2suQ29uZmlnRGF0YS5Tb3VsU3Rv\r\n            bmVUeXBlEhMKC01hdGVyaWFsSWRzGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulTypeInfo), ConfigDataSoulTypeInfo.Parser, new string[3] { "ID", "Type", "MaterialIds" }, null, null, null)
		}));
	}
}
