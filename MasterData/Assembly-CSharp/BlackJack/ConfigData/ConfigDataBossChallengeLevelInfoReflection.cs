using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQm9zc0NoYWxsZW5nZUxldmVsSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8i9wIKIENvbmZpZ0RhdGFCb3NzQ2hhbGxlbmdl\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEhUKDUJhdHRsZVNjZW5lSUQYAyABKAUS\n            EQoJQmFzZVNjb3JlGAQgASgFEhUKDUJhc2VTY29yZVBhcmEYBSABKAUSPwoJ\n            TGV2ZWxUeXBlGAYgASgOMiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQm9zc0No\n            YWxsZW5nZUxldmVsVHlwZRINCgVMZXZlbBgHIAEoBRIWCg5SZWNvbW1hbmRQ\n            b3dlchgIIAEoBRIZChFGaXJzdFJld2FyZERyb3BJZBgJIAEoBRIOCgZEcm9w\n            SWQYCiABKAUSMQoCVUkYCyABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5C\n            b3NzQ2hhbGxlbmdlVUkSGAoQRGVmb3JlRGlhbG9ndWVJZBgMIAEoBRIXCg9B\n            ZnRlckRpYWxvZ3VlSWQYDSABKAUSDQoFU3RhZ2UYDiADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeLevelInfo), ConfigDataBossChallengeLevelInfo.Parser, new string[13]
			{
				"ID", "BattleSceneID", "BaseScore", "BaseScorePara", "LevelType", "Level", "RecommandPower", "FirstRewardDropId", "DropId", "UI",
				"DeforeDialogueId", "AfterDialogueId", "Stage"
			}, null, null, null)
		}));
	}
}
