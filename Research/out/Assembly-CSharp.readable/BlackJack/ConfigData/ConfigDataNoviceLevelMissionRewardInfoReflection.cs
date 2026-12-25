using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNoviceLevelMissionRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNoviceLevelMissionRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhTm92aWNlTGV2ZWxNaXNzaW9uUmV3YXJkSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXgomQ29uZmlnRGF0YU5vdmljZUxl\r\n            dmVsTWlzc2lvblJld2FyZEluZm8SCgoCSUQYAiABKAUSEgoKRnJlZVJld2Fy\r\n            ZBgDIAEoBRIUCgxDaGFyZ2VSZXdhcmQYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNoviceLevelMissionRewardInfo), ConfigDataNoviceLevelMissionRewardInfo.Parser, new string[3] { "ID", "FreeReward", "ChargeReward" }, null, null, null)
		}));
	}
}
