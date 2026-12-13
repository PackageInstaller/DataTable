using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAdsReplaceWordInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAdsReplaceWordInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQWRzUmVwbGFjZVdvcmRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJFChxDb25maWdEYXRhQWRzUmVwbGFjZVdvcmRJbmZv\r\n            EgoKAklEGAIgASgFEgsKA1NyYxgDIAEoCRIMCgREZXN0GAQgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAdsReplaceWordInfo), ConfigDataAdsReplaceWordInfo.Parser, new string[3] { "ID", "Src", "Dest" }, null, null, null)
		}));
	}
}
