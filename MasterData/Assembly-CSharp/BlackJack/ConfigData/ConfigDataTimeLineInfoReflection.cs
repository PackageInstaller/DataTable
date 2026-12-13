using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTimeLineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTimeLineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhVGltZUxpbmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byI1ChZDb25maWdEYXRhVGltZUxpbmVJbmZvEgoKAklEGAIgASgF\r\n            Eg8KB1Jlc1BhdGgYAyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTimeLineInfo), ConfigDataTimeLineInfo.Parser, new string[2] { "ID", "ResPath" }, null, null, null)
		}));
	}
}
