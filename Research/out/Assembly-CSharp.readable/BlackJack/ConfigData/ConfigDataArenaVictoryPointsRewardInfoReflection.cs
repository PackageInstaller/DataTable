using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaVictoryPointsRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaVictoryPointsRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQXJlbmFWaWN0b3J5UG9pbnRzUmV3YXJkSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iWwomQ29uZmlnRGF0YUFyZW5hVmlj\r\n            dG9yeVBvaW50c1Jld2FyZEluZm8SCgoCSUQYAiABKAUSDgoGUmV3YXJkGAMg\r\n            ASgFEhUKDVZpY3RvcnlQb2ludHMYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaVictoryPointsRewardInfo), ConfigDataArenaVictoryPointsRewardInfo.Parser, new string[3] { "ID", "Reward", "VictoryPoints" }, null, null, null)
		}));
	}
}
