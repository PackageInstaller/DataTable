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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQ2hhcmFjdGVyQXRsYXNJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byJkChxDb25maWdEYXRhQ2hhcmFjdGVyQXRsYXNJbmZv\n            EgoKAklEGAIgASgFEhUKDUF0bGFzUHJpb3JpdHkYAyABKAUSEQoJTG9jYXRp\n            b25zGAQgAygFEg4KBk9yaWdpbhgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterAtlasInfo), ConfigDataCharacterAtlasInfo.Parser, new string[4] { "ID", "AtlasPriority", "Locations", "Origin" }, null, null, null)
		}));
	}
}
