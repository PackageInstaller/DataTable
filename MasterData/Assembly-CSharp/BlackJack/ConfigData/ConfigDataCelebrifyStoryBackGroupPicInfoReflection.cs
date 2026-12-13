using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryBackGroupPicInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryBackGroupPicInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlCYWNrR3JvdXBQaWNJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJLCihDb25maWdEYXRhQ2VsZWJy\n            aWZ5U3RvcnlCYWNrR3JvdXBQaWNJbmZvEgoKAklEGAIgASgFEhMKC1BpY3R1\n            cmVQYXRoGAMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryBackGroupPicInfo), ConfigDataCelebrifyStoryBackGroupPicInfo.Parser, new string[2] { "ID", "PicturePath" }, null, null, null)
		}));
	}
}
