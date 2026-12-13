using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEnchantmentScrollSelectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEnchantmentScrollSelectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhRW5jaGFudG1lbnRTY3JvbGxTZWxlY3RJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLWAQolQ29uZmlnRGF0YUVuY2hhbnRt\r\n            ZW50U2Nyb2xsU2VsZWN0SW5mbxIKCgJJRBgCIAEoBRIxCglOZWVkSXRlbXMY\r\n            AyADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxJLChZTZWxl\r\n            Y3RUaW1lc1Jld2FyZEluZm9zGAQgAygLMisuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU2VsZWN0VGltZXNSZXdhcmRJbmZvEg4KBlJld2FyZBgFIAEoBRIRCglG\r\n            cmVlVGltZXMYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEnchantmentScrollSelectInfo), ConfigDataEnchantmentScrollSelectInfo.Parser, new string[5] { "ID", "NeedItems", "SelectTimesRewardInfos", "Reward", "FreeTimes" }, null, null, null)
		}));
	}
}
