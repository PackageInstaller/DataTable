using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BossChallengeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BossChallengeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChNCb3NzQ2hhbGxlbmdlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2waEkNvbW1vbkRlZmluZS5wcm90byIuChtCb3NzQ2hhbGxlbmdlQmF0\r\n            dGxlU3RhcnRSZXESDwoHTGV2ZWxJZBgBIAEoBSKCAQobQm9zc0NoYWxsZW5n\r\n            ZUJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIg\r\n            ASgFEkIKCUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8iuwEKHEJvc3NDaGFsbGVuZ2VC\r\n            YXR0bGVGaW5pc2hSZXESDwoHTGV2ZWxJZBgBIAEoBRI8CgZSZWNvcmQYAiAB\r\n            KAsyLC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlUmVj\r\n            b3JkEkwKDlN0YXRpc3RpY3NJbmZvGAMgASgLMjQuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0JhdHRsZVN0YXRpc3RpY3NJbmZvIu0CChxCb3Nz\r\n            Q2hhbGxlbmdlQmF0dGxlRmluaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdM\r\n            ZXZlbElkGAIgASgFEhIKCkxldmVsU2NvcmUYAyABKAUSRgoRQ2xlYXJMZXZl\r\n            bFJld2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wu\r\n            UHJvQmFnSXRlbUluZm8SRwoSQWNoaWV2ZW1lbnRSZXdhcmRzGAUgAygLMisu\r\n            QmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkQK\r\n            D1RyZWFzdXJlUmV3YXJkcxgGIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJBCgxTY29yZVJld2FyZHMYByADKAsy\r\n            Ky5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8i\r\n            LwodQm9zc0NoYWxsZW5nZVJlc2V0Tm9kZUluZm9SZXESDgoGTm9kZUlkGAEg\r\n            ASgFIj8KHUJvc3NDaGFsbGVuZ2VSZXNldE5vZGVJbmZvQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIOCgZOb2RlSWQYAiABKAViBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(BossChallengeBattleStartReq), BossChallengeBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeBattleStartAck), BossChallengeBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeBattleFinishReq), BossChallengeBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeBattleFinishAck), BossChallengeBattleFinishAck.Parser, new string[7] { "Result", "LevelId", "LevelScore", "ClearLevelRewards", "AchievementRewards", "TreasureRewards", "ScoreRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeResetNodeInfoReq), BossChallengeResetNodeInfoReq.Parser, new string[1] { "NodeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeResetNodeInfoAck), BossChallengeResetNodeInfoAck.Parser, new string[2] { "Result", "NodeId" }, null, null, null)
		}));
	}
}
