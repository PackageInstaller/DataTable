using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CloudGalleryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CloudGalleryReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJDbG91ZEdhbGxlcnkucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIi0KGkNsb3VkR2FsbGVyeUJhdHRs\r\n            ZVJlc2V0UmVxEg8KB0VudHJ5SWQYASABKAUiPQoaQ2xvdWRHYWxsZXJ5QmF0\r\n            dGxlUmVzZXRBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0VudHJ5SWQYAiABKAUi\r\n            MQoZQ2xvdWRHYWxsZXJ5QmF0dGxlSW5pdFJlcRIUCgxEaWZmaWN1bHR5SWQY\r\n            ASABKAUiVgoZQ2xvdWRHYWxsZXJ5QmF0dGxlSW5pdEFjaxIOCgZSZXN1bHQY\r\n            ASABKAUSFAoMRGlmZmljdWx0eUlkGAIgASgFEhMKC0xldmVsSWRMaXN0GAMg\r\n            AygFIi0KGkNsb3VkR2FsbGVyeUJhdHRsZVN0YXJ0UmVxEg8KB0xldmVsSWQY\r\n            ASABKAUigQEKGkNsb3VkR2FsbGVyeUJhdHRsZVN0YXJ0QWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIPCgdMZXZlbElkGAIgASgFEkIKCUJlZ2luSW5mbxgDIAEoCzIv\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbklu\r\n            Zm8iugEKG0Nsb3VkR2FsbGVyeUJhdHRsZUZpbmlzaFJlcRIPCgdMZXZlbElk\r\n            GAEgASgFEjwKBlJlY29yZBgCIAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0luZm8YAyAB\r\n            KAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlU3Rh\r\n            dGlzdGljc0luZm8iigEKG0Nsb3VkR2FsbGVyeUJhdHRsZUZpbmlzaEFjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEoBRIUCgxEaWZmaWN1bHR5\r\n            SWQYAyABKAUSGAoQU2NvcmVSZXdhcmRDb3VudBgEIAEoBRIaChJDb21wbGV0\r\n            ZUNoYXJJZExpc3QYBSADKAUiQAohQ2xvdWRHYWxsZXJ5UmVjZWl2ZVNjb3Jl\r\n            UmV3YXJkUmVxEhsKE1RhcmdldFNjb3JlUmV3YXJkSWQYASABKAUijgEKIUNs\r\n            b3VkR2FsbGVyeVJlY2VpdmVTY29yZVJld2FyZEFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSGwoTVGFyZ2V0U2NvcmVSZXdhcmRJZBgCIAEoBRI8CgdSZXdhcmRzGAMg\r\n            AygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1J\r\n            bmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[10]
		{
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleResetReq), CloudGalleryBattleResetReq.Parser, new string[1] { "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleResetAck), CloudGalleryBattleResetAck.Parser, new string[2] { "Result", "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleInitReq), CloudGalleryBattleInitReq.Parser, new string[1] { "DifficultyId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleInitAck), CloudGalleryBattleInitAck.Parser, new string[3] { "Result", "DifficultyId", "LevelIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleStartReq), CloudGalleryBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleStartAck), CloudGalleryBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleFinishReq), CloudGalleryBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryBattleFinishAck), CloudGalleryBattleFinishAck.Parser, new string[5] { "Result", "LevelId", "DifficultyId", "ScoreRewardCount", "CompleteCharIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryReceiveScoreRewardReq), CloudGalleryReceiveScoreRewardReq.Parser, new string[1] { "TargetScoreRewardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CloudGalleryReceiveScoreRewardAck), CloudGalleryReceiveScoreRewardAck.Parser, new string[3] { "Result", "TargetScoreRewardId", "Rewards" }, null, null, null)
		}));
	}
}
