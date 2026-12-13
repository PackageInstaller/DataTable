using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShrineBonusRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShrineBonusRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhU2hyaW5lQm9udXNSZXdhcmQucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIksKG0NvbmZpZ0RhdGFTaHJpbmVCb251c1Jld2FyZBIK\r\n            CgJJRBgCIAEoBRIgChhHZXRSZXdhcmRUaXRsZVdvcmRTdHJLZXkYAyABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShrineBonusReward), ConfigDataShrineBonusReward.Parser, new string[2] { "ID", "GetRewardTitleWordStrKey" }, null, null, null)
		}));
	}
}
