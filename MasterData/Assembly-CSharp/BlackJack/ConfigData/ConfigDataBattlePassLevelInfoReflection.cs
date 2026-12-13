using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattlePassLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattlePassLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQmF0dGxlUGFzc0xldmVsSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iswEKHUNvbmZpZ0RhdGFCYXR0bGVQYXNzTGV2ZWxJ\n            bmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEhQKDE5vcm1hbFJld2Fy\n            ZBgEIAEoBRIVCg1BZHZhbmNlUmV3YXJkGAUgASgFEhQKDEJhdHRsZVBhc3NJ\n            ZBgGIAEoBRINCgVQcmljZRgHIAEoBRILCgNFeHAYCCABKAUSGAoQTmV4dFBy\n            ZXZpZXdMZXZlbBgJIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattlePassLevelInfo), ConfigDataBattlePassLevelInfo.Parser, new string[8] { "ID", "Level", "NormalReward", "AdvanceReward", "BattlePassId", "Price", "Exp", "NextPreviewLevel" }, null, null, null)
		}));
	}
}
