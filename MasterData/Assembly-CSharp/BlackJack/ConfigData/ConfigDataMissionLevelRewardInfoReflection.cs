using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMissionLevelRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMissionLevelRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhTWlzc2lvbkxldmVsUmV3YXJkSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iUQogQ29uZmlnRGF0YU1pc3Npb25MZXZlbFJl\r\n            d2FyZEluZm8SCgoCSUQYAiABKAUSDQoFTGV2ZWwYAyADKAUSEgoKRHJvcFJl\r\n            d2FyZBgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMissionLevelRewardInfo), ConfigDataMissionLevelRewardInfo.Parser, new string[3] { "ID", "Level", "DropReward" }, null, null, null)
		}));
	}
}
