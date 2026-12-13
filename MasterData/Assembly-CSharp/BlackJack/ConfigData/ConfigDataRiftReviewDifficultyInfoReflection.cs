using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftReviewDifficultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftReviewDifficultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhUmlmdFJldmlld0RpZmZpY3VsdHlJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byL7AQoiQ29uZmlnRGF0YVJpZnRSZXZpZXdE\n            aWZmaWN1bHR5SW5mbxIKCgJJRBgCIAEoBRI+CgpEaWZmaWN1bHR5GAMgASgO\n            MiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmlmdENoYXB0ZXJEaWZmaWN1bHQS\n            FgoOUmVjb21tZW5kTGV2ZWwYBCABKAUSNwoJTWF4UmV3YXJkGAUgAygLMiQu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmlmdFNob3dSZXdhcmQSGwoTVHJlYXN1\n            cmVCb3hJY29uUGF0aBgGIAEoCRIbChNBY2hpZXZlbWVudEljb25QYXRoGAcg\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewDifficultyInfo), ConfigDataRiftReviewDifficultyInfo.Parser, new string[6] { "ID", "Difficulty", "RecommendLevel", "MaxReward", "TreasureBoxIconPath", "AchievementIconPath" }, null, null, null)
		}));
	}
}
