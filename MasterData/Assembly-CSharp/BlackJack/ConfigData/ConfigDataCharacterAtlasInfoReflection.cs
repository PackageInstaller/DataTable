using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterAtlasInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterAtlasInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQ2hhcmFjdGVyQXRsYXNJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJkChxDb25maWdEYXRhQ2hhcmFjdGVyQXRsYXNJbmZv\r\n            EgoKAklEGAIgASgFEhUKDUF0bGFzUHJpb3JpdHkYAyABKAUSEQoJTG9jYXRp\r\n            b25zGAQgAygFEg4KBk9yaWdpbhgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterAtlasInfo), ConfigDataCharacterAtlasInfo.Parser, new string[4] { "ID", "AtlasPriority", "Locations", "Origin" }, null, null, null)
		}));
	}
}
