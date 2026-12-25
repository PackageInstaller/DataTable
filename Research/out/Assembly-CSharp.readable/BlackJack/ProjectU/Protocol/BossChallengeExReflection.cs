using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BossChallengeExReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BossChallengeExReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVCb3NzQ2hhbGxlbmdlRXgucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIjAKHUJvc3NDaGFsbGVuZ2VF\r\n            eEJhdHRsZVN0YXJ0UmVxEg8KB0xldmVsSWQYASABKAUihAEKHUJvc3NDaGFs\r\n            bGVuZ2VFeEJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZl\r\n            bElkGAIgASgFEkIKCUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8i0gEKHkJvc3NDaGFs\r\n            bGVuZ2VFeEJhdHRsZUZpbmlzaFJlcRIPCgdMZXZlbElkGAEgASgFEhMKC0lz\r\n            T3ZlcndyaXRlGAIgASgIEjwKBlJlY29yZBgDIAEoCzIsLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGlj\r\n            c0luZm8YBCABKAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmF0dGxlU3RhdGlzdGljc0luZm8irQIKHkJvc3NDaGFsbGVuZ2VFeEJhdHRs\r\n            ZUZpbmlzaEFjaxIOCgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEoBRIT\r\n            CgtJc092ZXJ3cml0ZRgDIAEoCBJGChFDbGVhckxldmVsUmV3YXJkcxgEIAMo\r\n            CzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5m\r\n            bxJHChJBY2hpZXZlbWVudFJld2FyZHMYBSADKAsyKy5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SRAoPVHJlYXN1cmVSZXdh\r\n            cmRzGAYgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            Z0l0ZW1JbmZvIjMKIEJvc3NDaGFsbGVuZ2VFeFJlc2V0TGV2ZWxJbmZvUmVx\r\n            Eg8KB0xldmVsSWQYASABKAUiQwogQm9zc0NoYWxsZW5nZUV4UmVzZXRMZXZl\r\n            bEluZm9BY2sSDgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUiQwog\r\n            Qm9zc0NoYWxsZW5nZUV4UmFua1Jlc3VsdEluZm9SZXESDgoGVXNlcklkGAEg\r\n            ASgJEg8KB0VudHJ5SWQYAiABKAUiogEKIEJvc3NDaGFsbGVuZ2VFeFJhbmtS\r\n            ZXN1bHRJbmZvQWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZVc2VySWQYAiABKAkS\r\n            DwoHRW50cnlJZBgDIAEoBRJNCgpSZXN1bHRJbmZvGAQgASgLMjkuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jvc3NDaGFsbGVuZ2VFeFJlc3Vs\r\n            dEluZm8iMAodQm9zc0NoYWxsZW5nZUV4QmF0dGxlU3dlZXBSZXESDwoHTGV2\r\n            ZWxJZBgBIAEoBSJ+Ch1Cb3NzQ2hhbGxlbmdlRXhCYXR0bGVTd2VlcEFjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEoBRI8CgdSZXdhcmRzGAMg\r\n            AygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1J\r\n            bmZvIkIKIFByb0Jvc3NDaGFsbGVuZ2VFeHRGb3JtYXRpb25JbmZvEg0KBUlu\r\n            ZGV4GAEgASgFEg8KB0NoYXJJZHMYAiADKAUijAEKJVByb0Jvc3NDaGFsbGVu\r\n            Z2VFeHRTaWduRm9ybWF0aW9uc0luZm8SDAoEU2lnbhgBIAEoBRJVCg5Gb3Jt\r\n            YXRpb25JbmZvcxgCIAMoCzI9LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9Cb3NzQ2hhbGxlbmdlRXh0Rm9ybWF0aW9uSW5mbyJkCh5Cb3NzQ2hh\r\n            bGxlbmdlRXhGb3JtYXRpb25TZXRSZXESDwoHTGV2ZWxJZBgCIAEoBRIPCgdJ\r\n            c0VxdWlwGAMgASgIEg8KB0NoYXJJZHMYBCADKAUSDwoHSXNSZXNldBgFIAEo\r\n            CCJ0Ch5Cb3NzQ2hhbGxlbmdlRXhGb3JtYXRpb25TZXRBY2sSDgoGUmVzdWx0\r\n            GAEgASgFEg8KB0xldmVsSWQYAiABKAUSDwoHSXNFcXVpcBgDIAEoCBIPCgdD\r\n            aGFySWRzGAQgAygFEg8KB0lzUmVzZXQYBSABKAgiMwogQm9zc0NoYWxsZW5n\r\n            ZUV4Rm9ybWF0aW9uUmVzZXRSZXESDwoHRW50cnlJZBgCIAEoBSJDCiBCb3Nz\r\n            Q2hhbGxlbmdlRXhGb3JtYXRpb25SZXNldEFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DwoHRW50cnlJZBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[16]
		{
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleStartReq), BossChallengeExBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleStartAck), BossChallengeExBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleFinishReq), BossChallengeExBattleFinishReq.Parser, new string[4] { "LevelId", "IsOverwrite", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleFinishAck), BossChallengeExBattleFinishAck.Parser, new string[6] { "Result", "LevelId", "IsOverwrite", "ClearLevelRewards", "AchievementRewards", "TreasureRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExResetLevelInfoReq), BossChallengeExResetLevelInfoReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExResetLevelInfoAck), BossChallengeExResetLevelInfoAck.Parser, new string[2] { "Result", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExRankResultInfoReq), BossChallengeExRankResultInfoReq.Parser, new string[2] { "UserId", "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExRankResultInfoAck), BossChallengeExRankResultInfoAck.Parser, new string[4] { "Result", "UserId", "EntryId", "ResultInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleSweepReq), BossChallengeExBattleSweepReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExBattleSweepAck), BossChallengeExBattleSweepAck.Parser, new string[3] { "Result", "LevelId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBossChallengeExtFormationInfo), ProBossChallengeExtFormationInfo.Parser, new string[2] { "Index", "CharIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBossChallengeExtSignFormationsInfo), ProBossChallengeExtSignFormationsInfo.Parser, new string[2] { "Sign", "FormationInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExFormationSetReq), BossChallengeExFormationSetReq.Parser, new string[4] { "LevelId", "IsEquip", "CharIds", "IsReset" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExFormationSetAck), BossChallengeExFormationSetAck.Parser, new string[5] { "Result", "LevelId", "IsEquip", "CharIds", "IsReset" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExFormationResetReq), BossChallengeExFormationResetReq.Parser, new string[1] { "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BossChallengeExFormationResetAck), BossChallengeExFormationResetAck.Parser, new string[2] { "Result", "EntryId" }, null, null, null)
		}));
	}
}
