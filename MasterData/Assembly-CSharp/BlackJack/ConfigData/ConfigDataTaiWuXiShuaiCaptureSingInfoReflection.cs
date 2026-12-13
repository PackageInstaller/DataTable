using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiCaptureSingInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiCaptureSingInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpQ2FwdHVyZVNpbmdJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLIAgolQ29uZmlnRGF0YVRhaVd1WGlT\r\n            aHVhaUNhcHR1cmVTaW5nSW5mbxIKCgJJRBgCIAEoBRIWCg5FYXJseVNpbmdl\r\n            ck1pbhgDIAEoBRIWCg5FYXJseVNpbmdlck1heBgEIAEoBRIbChNFYXJseVN0\r\n            YXJ0VGltZU1heE1zGAUgASgFEhoKEkxhdGVTdGFydFRpbWVNaW5NcxgGIAEo\r\n            BRIaChJMYXRlU3RhcnRUaW1lTWF4TXMYByABKAUSFgoOU2lsZW50Q291bnRN\r\n            aW4YCCABKAUSFgoOU2lsZW50Q291bnRNYXgYCSABKAUSFwoPU2VnbWVudENv\r\n            dW50TWluGAogASgFEhcKD1NlZ21lbnRDb3VudE1heBgLIAEoBRIZChFGb3Jj\r\n            ZUxvdWRQcm9ncmVzcxgMIAEoBRIRCglMb3VkTGV2ZWwYDSABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiCaptureSingInfo), ConfigDataTaiWuXiShuaiCaptureSingInfo.Parser, new string[12]
			{
				"ID", "EarlySingerMin", "EarlySingerMax", "EarlyStartTimeMaxMs", "LateStartTimeMinMs", "LateStartTimeMaxMs", "SilentCountMin", "SilentCountMax", "SegmentCountMin", "SegmentCountMax",
				"ForceLoudProgress", "LoudLevel"
			}, null, null, null)
		}));
	}
}
