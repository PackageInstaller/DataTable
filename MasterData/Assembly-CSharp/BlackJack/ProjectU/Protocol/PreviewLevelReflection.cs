using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class PreviewLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PreviewLevelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJQcmV2aWV3TGV2ZWwucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIkEKGlByZXZpZXdMZXZlbEJhdHRs\r\n            ZVN0YXJ0UmVxEhIKCkNhcmRQb29sSWQYASABKAUSDwoHTGV2ZWxJZBgCIAEo\r\n            BSKbAQoaUHJldmlld0xldmVsQmF0dGxlU3RhcnRBY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEhIKCkNhcmRQb29sSWQYAiABKAUSDwoHTGV2ZWxJZBgDIAEoBRJICg9C\r\n            YXR0bGVCZWdpbkluZm8YBCABKAsyLy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQmF0dGxlQmVnaW5JbmZvItQBChtQcmV2aWV3TGV2ZWxCYXR0\r\n            bGVGaW5pc2hSZXESEgoKQ2FyZFBvb2xJZBgBIAEoBRIPCgdMZXZlbElkGAIg\r\n            ASgFEkIKDEJhdHRsZVJlcG9ydBgDIAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0luZm8Y\r\n            BCABKAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxl\r\n            U3RhdGlzdGljc0luZm8iiQIKG1ByZXZpZXdMZXZlbEJhdHRsZUZpbmlzaEFj\r\n            axIOCgZSZXN1bHQYASABKAUSEgoKQ2FyZFBvb2xJZBgCIAEoBRIPCgdMZXZl\r\n            bElkGAMgASgFEg0KBUlzV2luGAQgASgIEhYKDkFjaGlldmVtZW50SWRzGAUg\r\n            AygFEkUKEENvbXBsZXRlZFJld2FyZHMYBiADKAsyKy5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SRwoSQWNoaWV2ZW1lbnRS\r\n            ZXdhcmRzGAcgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlBy\r\n            b0JhZ0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(PreviewLevelBattleStartReq), PreviewLevelBattleStartReq.Parser, new string[2] { "CardPoolId", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PreviewLevelBattleStartAck), PreviewLevelBattleStartAck.Parser, new string[4] { "Result", "CardPoolId", "LevelId", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PreviewLevelBattleFinishReq), PreviewLevelBattleFinishReq.Parser, new string[4] { "CardPoolId", "LevelId", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PreviewLevelBattleFinishAck), PreviewLevelBattleFinishAck.Parser, new string[7] { "Result", "CardPoolId", "LevelId", "IsWin", "AchievementIds", "CompletedRewards", "AchievementRewards" }, null, null, null)
		}));
	}
}
