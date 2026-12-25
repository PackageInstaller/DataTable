using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleCharacterExpInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleCharacterExpInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVDaGFyYWN0ZXJFeHBJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ3CitDb25maWdEYXRhQ1Ry\r\n            aWRpdGlvbmFsU3R5bGVDaGFyYWN0ZXJFeHBJbmZvEgoKAklEGAIgASgFEg8K\r\n            B0tpbGxFeHAYAyABKAUSEQoJS2lsbFNjb3JlGAQgASgFEhgKEEtpbGxCdWZH\r\n            cm91cExpc3QYBSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleCharacterExpInfo), ConfigDataCTriditionalStyleCharacterExpInfo.Parser, new string[4] { "ID", "KillExp", "KillScore", "KillBufGroupList" }, null, null, null)
		}));
	}
}
