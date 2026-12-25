using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQm9zc0NoYWxsZW5nZVJld2FyZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIl8KIUNvbmZpZ0RhdGFCb3NzQ2hhbGxlbmdl\r\n            UmV3YXJkSW5mbxIKCgJJRBgCIAEoBRINCgVTY29yZRgDIAEoBRIOCgZSZXdh\r\n            cmQYBCABKAUSDwoHRW50cnlJZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeRewardInfo), ConfigDataBossChallengeRewardInfo.Parser, new string[4] { "ID", "Score", "Reward", "EntryId" }, null, null, null)
		}));
	}
}
