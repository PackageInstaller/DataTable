using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildExpeditionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildExpeditionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhR3VpbGRFeHBlZGl0aW9uSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i2QEKHUNvbmZpZ0RhdGFHdWlsZEV4cGVkaXRpb25J\r\n            bmZvEgoKAklEGAIgASgFEg0KBVRpdGxlGAMgASgJEgwKBERlc2MYBCABKAkS\r\n            FgoORmlnaHRTdGFydFRpbWUYBSABKAkSFAoMRmlnaHRFbmRUaW1lGAYgASgJ\r\n            EhcKD1Jld2FyZFN0YXJ0VGltZRgHIAEoCRIWCg5Cb3NzU3RhcnRMZXZlbBgI\r\n            IAEoBRIUCgxCb3NzRW5kTGV2ZWwYCSABKAUSGgoSQm9zc01haWxUZW1wbGF0\r\n            ZUlkGAogASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildExpeditionInfo), ConfigDataGuildExpeditionInfo.Parser, new string[9] { "ID", "Title", "Desc", "FightStartTime", "FightEndTime", "RewardStartTime", "BossStartLevel", "BossEndLevel", "BossMailTemplateId" }, null, null, null)
		}));
	}
}
