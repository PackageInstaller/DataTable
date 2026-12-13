using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkipMessageInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkipMessageInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU2tpcE1lc3NhZ2VJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJTChlDb25maWdEYXRhU2tpcE1lc3NhZ2VJbmZvEgoKAklE\r\n            GAIgASgFEhMKC1RpdGxlU3RyS2V5GAMgASgJEhUKDUNvbnRlbnRTdHJLZXkY\r\n            BCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkipMessageInfo), ConfigDataSkipMessageInfo.Parser, new string[3] { "ID", "TitleStrKey", "ContentStrKey" }, null, null, null)
		}));
	}
}
