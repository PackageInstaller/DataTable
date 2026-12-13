using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenGuildHallMonsterRefinerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenGuildHallMonsterRefinerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhU291U2hlbkd1aWxkSGFsbE1vbnN0ZXJSZWZpbmVySW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ilgIKLENvbmZpZ0RhdGFT\r\n            b3VTaGVuR3VpbGRIYWxsTW9uc3RlclJlZmluZXJJbmZvEgoKAklEGAIgASgF\r\n            EhMKC1VubG9ja0NvbmRzGAMgAygFEhkKEUd1aWxkSGFsbEJhc2VSYXRlGAQg\r\n            ASgFEhUKDVJld2FyZENhcmROdW0YBSABKAUSPQoPUmV3YXJkQ2FyZHNJbmZv\r\n            GAYgAygLMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmV3YXJkQ2FyZEluZm8S\r\n            FQoNUmV3YXJkWWFvQ2hlbhgHIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAggASgF\r\n            EhIKCkRheVBlcmlvZHMYCSABKAUSEgoKTmFtZVN0cktleRgKIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenGuildHallMonsterRefinerInfo), ConfigDataSouShenGuildHallMonsterRefinerInfo.Parser, new string[9] { "ID", "UnlockConds", "GuildHallBaseRate", "RewardCardNum", "RewardCardsInfo", "RewardYaoChen", "BattleSceneId", "DayPeriods", "NameStrKey" }, null, null, null)
		}));
	}
}
