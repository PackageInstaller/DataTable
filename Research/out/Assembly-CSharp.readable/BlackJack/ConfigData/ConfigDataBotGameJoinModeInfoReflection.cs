using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameJoinModeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameJoinModeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQm90R2FtZUpvaW5Nb2RlSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8izwIKHUNvbmZpZ0RhdGFCb3RHYW1lSm9pbk1vZGVJ\r\n            bmZvEgoKAklEGAIgASgFEjsKCEpvaW5Nb2RlGAMgASgOMikuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQm90R2FtZUpvaW5Nb2RlVHlwZRIRCglTY29yZUJhc2UY\r\n            BCABKAUSNwoGTXVsdGllGAUgAygLMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Sm9pbk1vZGVSYW5nZUluZm8SNwoIUmFua1R5cGUYBiABKA4yJS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5SYW5raW5nTGlzdFR5cGUSDgoGUmFua1AwGAcgAygF\r\n            Ej0KDk11bHRpUmFua1R5cGVzGAggAygOMiUuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuUmFua2luZ0xpc3RUeXBlEhEKCVJlc0lkTGlzdBgJIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameJoinModeInfo), ConfigDataBotGameJoinModeInfo.Parser, new string[8] { "ID", "JoinMode", "ScoreBase", "Multie", "RankType", "RankP0", "MultiRankTypes", "ResIdList" }, null, null, null)
		}));
	}
}
