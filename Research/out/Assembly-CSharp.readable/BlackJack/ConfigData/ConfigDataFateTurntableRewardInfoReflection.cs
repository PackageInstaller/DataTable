using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFateTurntableRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFateTurntableRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRmF0ZVR1cm50YWJsZVJld2FyZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIncKIUNvbmZpZ0RhdGFGYXRlVHVybnRhYmxl\r\n            UmV3YXJkSW5mbxIKCgJJRBgCIAEoBRINCgVUaXRsZRgDIAEoCRIOCgZSZXdh\r\n            cmQYBCABKAUSFwoPQWNjTG90dGVyeVRpbWVzGAUgASgFEg4KBldlaWdodBgG\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFateTurntableRewardInfo), ConfigDataFateTurntableRewardInfo.Parser, new string[5] { "ID", "Title", "Reward", "AccLotteryTimes", "Weight" }, null, null, null)
		}));
	}
}
