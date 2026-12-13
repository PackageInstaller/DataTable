using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampMusicCategoryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampMusicCategoryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2FtcE11c2ljQ2F0ZWdvcnlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJPCh9Db25maWdEYXRhQ2FtcE11c2ljQ2F0ZWdv\r\n            cnlJbmZvEgoKAklEGAIgASgFEgwKBFNvcnQYAyABKAUSEgoKTmFtZVN0cktl\r\n            eRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampMusicCategoryInfo), ConfigDataCampMusicCategoryInfo.Parser, new string[3] { "ID", "Sort", "NameStrKey" }, null, null, null)
		}));
	}
}
