using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRechargeRebatesMultiRewardsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRechargeRebatesMultiRewardsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhUmVjaGFyZ2VSZWJhdGVzTXVsdGlSZXdhcmRzSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ifgopQ29uZmlnRGF0YVJlY2hh\r\n            cmdlUmViYXRlc011bHRpUmV3YXJkc0luZm8SCgoCSUQYAiABKAUSFAoMTXVs\r\n            dGlSZXdhcmRzGAMgAygFEhMKC1RpdGxlU3RyS2V5GAQgASgJEhoKElJld2Fy\r\n            ZFRpdGxlc1N0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRechargeRebatesMultiRewardsInfo), ConfigDataRechargeRebatesMultiRewardsInfo.Parser, new string[4] { "ID", "MultiRewards", "TitleStrKey", "RewardTitlesStrKey" }, null, null, null)
		}));
	}
}
