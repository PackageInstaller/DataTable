using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateWeeklyRewardRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateWeeklyRewardRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhVGVhcmxlc3NHYXRlV2Vla2x5UmV3YXJkUnVsZUluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInoKKkNvbmZpZ0RhdGFUZWFy\n            bGVzc0dhdGVXZWVrbHlSZXdhcmRSdWxlSW5mbxIKCgJJRBgCIAEoBRINCgVJ\n            bmRleBgDIAEoBRIQCghNaW5TY29yZRgEIAEoBRIQCghSZXdhcmRJZBgFIAEo\n            BRINCgVHcm91cBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateWeeklyRewardRuleInfo), ConfigDataTearlessGateWeeklyRewardRuleInfo.Parser, new string[5] { "ID", "Index", "MinScore", "RewardId", "Group" }, null, null, null)
		}));
	}
}
