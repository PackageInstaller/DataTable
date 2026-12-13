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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjJDb25maWdEYXRhU291U2hlbkd1aWxkSGFsbE1vbnN0ZXJSZWZpbmVySW5m\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ilgIKLENvbmZpZ0RhdGFT\n            b3VTaGVuR3VpbGRIYWxsTW9uc3RlclJlZmluZXJJbmZvEgoKAklEGAIgASgF\n            EhMKC1VubG9ja0NvbmRzGAMgAygFEhkKEUd1aWxkSGFsbEJhc2VSYXRlGAQg\n            ASgFEhUKDVJld2FyZENhcmROdW0YBSABKAUSPQoPUmV3YXJkQ2FyZHNJbmZv\n            GAYgAygLMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmV3YXJkQ2FyZEluZm8S\n            FQoNUmV3YXJkWWFvQ2hlbhgHIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAggASgF\n            EhIKCkRheVBlcmlvZHMYCSABKAUSEgoKTmFtZVN0cktleRgKIAEoCWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenGuildHallMonsterRefinerInfo), ConfigDataSouShenGuildHallMonsterRefinerInfo.Parser, new string[9] { "ID", "UnlockConds", "GuildHallBaseRate", "RewardCardNum", "RewardCardsInfo", "RewardYaoChen", "BattleSceneId", "DayPeriods", "NameStrKey" }, null, null, null)
		}));
	}
}
