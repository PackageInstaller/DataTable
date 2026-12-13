using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAudioBundleMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAudioBundleMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQXVkaW9CdW5kbGVNYXBJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byJRChxDb25maWdEYXRhQXVkaW9CdW5kbGVNYXBJbmZv\n            EgoKAklEGAIgASgFEhEKCVNoZWV0TmFtZRgDIAEoCRISCgpCdW5kbGVOYW1l\n            GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAudioBundleMapInfo), ConfigDataAudioBundleMapInfo.Parser, new string[3] { "ID", "SheetName", "BundleName" }, null, null, null)
		}));
	}
}
