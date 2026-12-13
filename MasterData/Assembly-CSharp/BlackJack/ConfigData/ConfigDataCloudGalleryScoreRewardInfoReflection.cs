using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCloudGalleryScoreRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCloudGalleryScoreRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhQ2xvdWRHYWxsZXJ5U2NvcmVSZXdhcmRJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKfAQolQ29uZmlnRGF0YUNsb3VkR2Fs\n            bGVyeVNjb3JlUmV3YXJkSW5mbxIKCgJJRBgCIAEoBRINCgVTY29yZRgDIAEo\n            BRIVCg1SZXdhcmRHcm91cElkGAQgASgFEkQKEFVubG9ja0NvbmRpdGlvbnMY\n            BSADKAsyKi5CbGFja0phY2suQ29uZmlnRGF0YS5DbG91ZEdhbGxlcnlDb25k\n            SW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCloudGalleryScoreRewardInfo), ConfigDataCloudGalleryScoreRewardInfo.Parser, new string[4] { "ID", "Score", "RewardGroupId", "UnlockConditions" }, null, null, null)
		}));
	}
}
