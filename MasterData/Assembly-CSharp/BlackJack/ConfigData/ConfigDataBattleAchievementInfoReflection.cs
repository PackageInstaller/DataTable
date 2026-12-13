using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleAchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleAchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQmF0dGxlQWNoaWV2ZW1lbnRJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLTAQofQ29uZmlnRGF0YUJhdHRsZUFjaGlldmVt\n            ZW50SW5mbxIKCgJJRBgCIAEoBRIeChZBY2hpZXZlbWVudENvbmRpdGlvbklk\n            GAMgASgFEg4KBlJld2FyZBgEIAEoBRIOCgZJc0hpZGUYBSABKAgSPAoMQmF0\n            dGxlUmV3YXJkGAYgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxl\n            UmV3YXJkSW5mbxISCgpOYW1lU3RyS2V5GAcgASgJEhIKCkRlc2NTdHJLZXkY\n            CCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleAchievementInfo), ConfigDataBattleAchievementInfo.Parser, new string[7] { "ID", "AchievementConditionId", "Reward", "IsHide", "BattleReward", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
