using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStrategyContentReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStrategyContentReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU3RyYXRlZ3lDb250ZW50LnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJQChlDb25maWdEYXRhU3RyYXRlZ3lDb250ZW50EgoKAklE\r\n            GAIgASgFEhMKC1RpdGxlU3RyS2V5GAMgASgJEhIKCkRlc2NTdHJLZXkYBCAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStrategyContent), ConfigDataStrategyContent.Parser, new string[3] { "ID", "TitleStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
