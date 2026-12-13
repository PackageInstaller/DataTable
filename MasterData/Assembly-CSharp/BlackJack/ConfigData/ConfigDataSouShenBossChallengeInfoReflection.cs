using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenBossChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenBossChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhU291U2hlbkJvc3NDaGFsbGVuZ2VJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKdAgoiQ29uZmlnRGF0YVNvdVNoZW5Cb3Nz\r\n            Q2hhbGxlbmdlSW5mbxIKCgJJRBgCIAEoBRISCgpTaG93Qm9zc0lkGAMgASgF\r\n            EhUKDUJhdHRsZVNjZW5lSWQYBCABKAUSGgoSRGlzcGxheVVubG9ja0NvbmRz\r\n            GAUgAygFEhcKD1VubG9ja0NvbmRpdGlvbhgGIAMoBRJBCg1EYW1hZ2VSZXdh\r\n            cmRzGAcgAygLMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQm9zc0RhbWFnZVJl\r\n            d2FyZEluZm8SGwoTRGlzcGxheUFjaGlldmVtZW50cxgIIAMoBRISCgpOYW1l\r\n            U3RyS2V5GAkgASgJEhcKD1VubG9ja1RpcFN0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenBossChallengeInfo), ConfigDataSouShenBossChallengeInfo.Parser, new string[9] { "ID", "ShowBossId", "BattleSceneId", "DisplayUnlockConds", "UnlockCondition", "DamageRewards", "DisplayAchievements", "NameStrKey", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
