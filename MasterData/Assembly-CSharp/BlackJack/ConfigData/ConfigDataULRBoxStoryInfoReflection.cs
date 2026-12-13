using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRBoxStoryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRBoxStoryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhVUxSQm94U3RvcnlJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJuChlDb25maWdEYXRhVUxSQm94U3RvcnlJbmZvEgoKAklE\n            GAIgASgFEhMKC0NoYXJTdG9yeUlkGAMgASgFEhEKCVN0YXJ0VGltZRgEIAEo\n            CRINCgVBc3NldBgFIAEoCRIOCgZDaGFySWQYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxStoryInfo), ConfigDataULRBoxStoryInfo.Parser, new string[5] { "ID", "CharStoryId", "StartTime", "Asset", "CharId" }, null, null, null)
		}));
	}
}
