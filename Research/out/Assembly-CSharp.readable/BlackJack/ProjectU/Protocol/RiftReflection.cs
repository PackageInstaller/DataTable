using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RiftReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RiftReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpSaWZ0LnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byIoChNSaWZ0U2VjdGlvblN0YXJ0UmVxEhEKCVNl\r\n            Y3Rpb25JZBgBIAEoBSLAAQoTUmlmdFNlY3Rpb25TdGFydEFjaxIOCgZSZXN1\r\n            bHQYASABKAUSEQoJU2VjdGlvbklkGAIgASgFEkgKD0JhdHRsZUJlZ2luSW5m\r\n            bxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0\r\n            bGVCZWdpbkluZm8SPAoHUmV3YXJkcxgFIAMoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyLfAQocUmlmdEJhdHRsZVNl\r\n            Y3Rpb25GaW5pc2hlZFJlcRIRCglTZWN0aW9uSWQYASABKAUSQgoMQmF0dGxl\r\n            UmVwb3J0GAIgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlBy\r\n            b0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNzSW5mbxgDIAEoCzI0LkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVTdGF0aXN0aWNzSW5m\r\n            bxIaChJVc2VXb3JsZFJpZnRUaWNrZXQYBCABKAgikQQKHFJpZnRCYXR0bGVT\r\n            ZWN0aW9uRmluaXNoZWRBY2sSDgoGUmVzdWx0GAEgASgFEhEKCVNlY3Rpb25J\r\n            ZBgCIAEoBRINCgVJc1dpbhgDIAEoCBINCgVHcmFkZRgEIAEoBRI8CgdSZXdh\r\n            cmRzGAUgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            Z0l0ZW1JbmZvEhcKD0JhdHRsZVRyZWFzdXJlcxgGIAMoBRIWCg5BY2hpZXZl\r\n            bWVudElkcxgHIAMoBRJECg9UcmVhc3VyZVJld2FyZHMYCCADKAsyKy5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SRwoSQWNo\r\n            aWV2ZW1lbnRSZXdhcmRzGAkgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JhZ0l0ZW1JbmZvEkcKEk5vdmljZVNwZWVkUmV3YXJkcxgK\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbxJNChBGcmllbmRSZXdhcmRJbmZvGAsgASgLMjMuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0ZyaWVuZEFpZFJld2FyZEluZm8SGgoSVXNl\r\n            V29ybGRSaWZ0VGlja2V0GAwgASgIIjsKGFJpZnRCYXR0bGVTZWN0aW9uUmFp\r\n            ZFJlcRIRCglTZWN0aW9uSWQYASABKAUSDAoETnVtcxgCIAEoBSLSAQoYUmlm\r\n            dEJhdHRsZVNlY3Rpb25SYWlkQWNrEg4KBlJlc3VsdBgBIAEoBRIRCglTZWN0\r\n            aW9uSWQYAiABKAUSDAoETnVtcxgDIAEoBRI8CgdSZXdhcmRzGAQgAygLMisu\r\n            QmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkcK\r\n            Ek5vdmljZVNwZWVkUmV3YXJkcxgFIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyI8ChhSaWZ0Q2hhcHRlclJld2Fy\r\n            ZEdhaW5SZXESEQoJQ2hhcHRlcklkGAEgASgFEg0KBUluZGV4GAIgASgFIooB\r\n            ChhSaWZ0Q2hhcHRlclJld2FyZEdhaW5BY2sSDgoGUmVzdWx0GAEgASgFEhEK\r\n            CUNoYXB0ZXJJZBgCIAEoBRINCgVJbmRleBgDIAEoBRI8CgdSZXdhcmRzGAQg\r\n            AygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1J\r\n            bmZvIkQKElByb1JpZnRDaGFwdGVySW5mbxIRCglDaGFwdGVySWQYASABKAUS\r\n            GwoTR2FpbmVkUmV3YXJkSW5kZXhlcxgCIAMoBSJSChdQcm9SaWZ0U2VjdGlv\r\n            bkxldmVsSW5mbxIRCglTZWNpb250SWQYASABKAUSDQoFR3JhZGUYAiABKAUS\r\n            FQoNQ2hhbGxlbmdlTnVtcxgDIAEoBSIuChtSaWZ0UmVmcmVzaENoYWxsZW5n\r\n            ZU51bXNOdGYSDwoHVmVyc2lvbhgBIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[11]
		{
			new GeneratedClrTypeInfo(typeof(RiftSectionStartReq), RiftSectionStartReq.Parser, new string[1] { "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftSectionStartAck), RiftSectionStartAck.Parser, new string[4] { "Result", "SectionId", "BattleBeginInfo", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftBattleSectionFinishedReq), RiftBattleSectionFinishedReq.Parser, new string[4] { "SectionId", "BattleReport", "StatisticsInfo", "UseWorldRiftTicket" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftBattleSectionFinishedAck), RiftBattleSectionFinishedAck.Parser, new string[12]
			{
				"Result", "SectionId", "IsWin", "Grade", "Rewards", "BattleTreasures", "AchievementIds", "TreasureRewards", "AchievementRewards", "NoviceSpeedRewards",
				"FriendRewardInfo", "UseWorldRiftTicket"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftBattleSectionRaidReq), RiftBattleSectionRaidReq.Parser, new string[2] { "SectionId", "Nums" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftBattleSectionRaidAck), RiftBattleSectionRaidAck.Parser, new string[5] { "Result", "SectionId", "Nums", "Rewards", "NoviceSpeedRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftChapterRewardGainReq), RiftChapterRewardGainReq.Parser, new string[2] { "ChapterId", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftChapterRewardGainAck), RiftChapterRewardGainAck.Parser, new string[4] { "Result", "ChapterId", "Index", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProRiftChapterInfo), ProRiftChapterInfo.Parser, new string[2] { "ChapterId", "GainedRewardIndexes" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProRiftSectionLevelInfo), ProRiftSectionLevelInfo.Parser, new string[3] { "SeciontId", "Grade", "ChallengeNums" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftRefreshChallengeNumsNtf), RiftRefreshChallengeNumsNtf.Parser, new string[1] { "Version" }, null, null, null)
		}));
	}
}
