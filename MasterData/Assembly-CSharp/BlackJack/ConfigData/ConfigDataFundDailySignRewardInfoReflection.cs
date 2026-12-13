using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFundDailySignRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFundDailySignRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRnVuZERhaWx5U2lnblJld2FyZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIocBCiFDb25maWdEYXRhRnVuZERhaWx5U2ln\r\n            blJld2FyZEluZm8SCgoCSUQYAiABKAUSDgoGRnVuZElEGAMgASgFEhYKDkRh\r\n            aWx5U2lnbkNvdW50GAQgASgFEi4KBlJld2FyZBgFIAMoCzIeLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFundDailySignRewardInfo), ConfigDataFundDailySignRewardInfo.Parser, new string[4] { "ID", "FundID", "DailySignCount", "Reward" }, null, null, null)
		}));
	}
}
