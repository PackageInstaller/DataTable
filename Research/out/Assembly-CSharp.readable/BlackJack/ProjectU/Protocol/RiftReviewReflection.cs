using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RiftReviewReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RiftReviewReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChBSaWZ0UmV2aWV3LnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2waEkNvbW1vbkRlZmluZS5wcm90byIuChlSaWZ0UmV2aWV3U2VjdGlvblN0\r\n            YXJ0UmVxEhEKCVNlY3Rpb25JZBgBIAEoBSKIAQoZUmlmdFJldmlld1NlY3Rp\r\n            b25TdGFydEFjaxIOCgZSZXN1bHQYASABKAUSEQoJU2VjdGlvbklkGAIgASgF\r\n            EkgKD0JhdHRsZUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8iyQEKIlJpZnRSZXZpZXdC\r\n            YXR0bGVTZWN0aW9uRmluaXNoZWRSZXESEQoJU2VjdGlvbklkGAEgASgFEkIK\r\n            DEJhdHRsZVJlcG9ydBgCIAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0luZm8YAyABKAsy\r\n            NC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlU3RhdGlz\r\n            dGljc0luZm8iogMKIlJpZnRSZXZpZXdCYXR0bGVTZWN0aW9uRmluaXNoZWRB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhEKCVNlY3Rpb25JZBgCIAEoBRINCgVJc1dp\r\n            bhgDIAEoCBI8CgdSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEhcKD0JhdHRsZVRyZWFzdXJlcxgF\r\n            IAMoBRIWCg5BY2hpZXZlbWVudElkcxgGIAMoBRJECg9UcmVhc3VyZVJld2Fy\r\n            ZHMYByADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFn\r\n            SXRlbUluZm8SRwoSQWNoaWV2ZW1lbnRSZXdhcmRzGAggAygLMisuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkwKDVJlY29y\r\n            ZFJld2FyZHMYCSADKAsyNS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wu\r\n            UHJvUmlmdFJldmlld1NlY3Rpb25JbmZvIkEKIFJpZnRSZXZpZXdBY2hpZXZl\r\n            bWVudERpYWxvZ3VlUmVxEh0KFUFjaGlldmVtZW50RGlhbG9ndWVJZBgBIAEo\r\n            BSJRCiBSaWZ0UmV2aWV3QWNoaWV2ZW1lbnREaWFsb2d1ZUFjaxIOCgZSZXN1\r\n            bHQYASABKAUSHQoVQWNoaWV2ZW1lbnREaWFsb2d1ZUlkGAIgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(RiftReviewSectionStartReq), RiftReviewSectionStartReq.Parser, new string[1] { "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftReviewSectionStartAck), RiftReviewSectionStartAck.Parser, new string[3] { "Result", "SectionId", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftReviewBattleSectionFinishedReq), RiftReviewBattleSectionFinishedReq.Parser, new string[3] { "SectionId", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftReviewBattleSectionFinishedAck), RiftReviewBattleSectionFinishedAck.Parser, new string[9] { "Result", "SectionId", "IsWin", "Rewards", "BattleTreasures", "AchievementIds", "TreasureRewards", "AchievementRewards", "RecordRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftReviewAchievementDialogueReq), RiftReviewAchievementDialogueReq.Parser, new string[1] { "AchievementDialogueId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RiftReviewAchievementDialogueAck), RiftReviewAchievementDialogueAck.Parser, new string[2] { "Result", "AchievementDialogueId" }, null, null, null)
		}));
	}
}
