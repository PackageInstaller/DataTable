using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziTaskRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziTaskRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhTW96aVRhc2tSZXdhcmRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJcChxDb25maWdEYXRhTW96aVRhc2tSZXdhcmRJbmZv\r\n            EgoKAklEGAIgASgFEhEKCUNvbnRlbnRJZBgDIAEoBRINCgVTY29yZRgEIAEo\r\n            BRIOCgZSZXdhcmQYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziTaskRewardInfo), ConfigDataMoziTaskRewardInfo.Parser, new string[4] { "ID", "ContentId", "Score", "Reward" }, null, null, null)
		}));
	}
}
