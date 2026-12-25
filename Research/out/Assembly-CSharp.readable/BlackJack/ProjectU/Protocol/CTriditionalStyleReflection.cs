using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CTriditionalStyleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CTriditionalStyleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdDVHJpZGl0aW9uYWxTdHlsZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8ihAEKHVByb0NUcmlkaXRp\r\n            b25hbFN0eWxlTGV2ZWxJbmZvEg8KB0xldmVsSWQYASABKAUSEQoJRmlyc3RQ\r\n            YXNzGAIgASgIEj8KC0hpc1RvcFByb3BzGAMgAygLMiouQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0RpY3Rpb25hcnkixAIKHVByb0NUcmlkaXRp\r\n            b25hbFN0eWxlRW50cnlJbmZvEgoKAklkGAEgASgFEk4KCkxldmVsSW5mb3MY\r\n            AiADKAsyOi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQ1RyaWRp\r\n            dGlvbmFsU3R5bGVMZXZlbEluZm8SPgoKVG90YWxQcm9wcxgDIAMoCzIqLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9EaWN0aW9uYXJ5EhgKEElu\r\n            ZmluaXRUb3BEYW1hZ2UYBCABKAUSEQoJU3RhcnRUaW1lGAUgASgDEkMKD0V4\r\n            dEluZlRvcERhbWFnZRgGIAMoCzIqLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9EaWN0aW9uYXJ5EhUKDUV4dFJld2FyZFJhbmsYByABKAUidwoh\r\n            UHJvQ1RyaWRpdGlvbmFsU3R5bGVDb21wbGV0ZWRJbmZvEg8KB0VudHJ5SWQY\r\n            ASABKAUSQQoJQ2hhckluZm9zGAIgAygLMi4uQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0NoYXJTaW1wbGVJbmZvIlkKH0NUcmlkaXRpb25hbFN0\r\n            eWxlQmF0dGxlU3RhcnRSZXESDwoHRW50cnlJZBgCIAEoBRIPCgdMZXZlbElk\r\n            GAMgASgFEhQKDEluaXRTZWNyZXRJZBgEIAEoBSKtAQofQ1RyaWRpdGlvbmFs\r\n            U3R5bGVCYXR0bGVTdGFydEFjaxIOCgZSZXN1bHQYASABKAUSDwoHRW50cnlJ\r\n            ZBgCIAEoBRIPCgdMZXZlbElkGAMgASgFEhQKDEluaXRTZWNyZXRJZBgEIAEo\r\n            BRJCCglCZWdpbkluZm8YBSABKAsyLy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQmF0dGxlQmVnaW5JbmZvItABCiBDVHJpZGl0aW9uYWxTdHls\r\n            ZUJhdHRsZUZpbmlzaFJlcRIPCgdFbnRyeUlkGAIgASgFEg8KB0xldmVsSWQY\r\n            AyABKAUSPAoGUmVjb3JkGAQgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNzSW5mbxgFIAEo\r\n            CzI0LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVTdGF0\r\n            aXN0aWNzSW5mbyKSAQogQ1RyaWRpdGlvbmFsU3R5bGVCYXR0bGVGaW5pc2hB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEg8KB0VudHJ5SWQYAiABKAUSDwoHTGV2ZWxJ\r\n            ZBgDIAEoBRI8CgdSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvIkAKHUNUcmlkaXRpb25hbFN0eWxl\r\n            UmVjb3JkR2V0UmVxEg8KB0VudHJ5SWQYAiABKAUSDgoGVXNlcklkGAMgASgJ\r\n            IqYBCh1DVHJpZGl0aW9uYWxTdHlsZVJlY29yZEdldEFjaxIOCgZSZXN1bHQY\r\n            ASABKAUSDwoHRW50cnlJZBgCIAEoBRIOCgZVc2VySWQYAyABKAkSVAoMQ29t\r\n            cGxldGVJbmZvGAQgASgLMj4uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0NUcmlkaXRpb25hbFN0eWxlQ29tcGxldGVkSW5mbyJTCiBDVHJpZGl0\r\n            aW9uYWxTdHlsZUV4dFJlY29yZEdldFJlcRIPCgdFbnRyeUlkGAIgASgFEg4K\r\n            BlVzZXJJZBgDIAEoCRIOCgZTdWJDYXQYBCABKAUivAEKIENUcmlkaXRpb25h\r\n            bFN0eWxlRXh0UmVjb3JkR2V0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdFbnRy\r\n            eUlkGAIgASgFEg4KBlVzZXJJZBgDIAEoCRIOCgZTdWJDYXQYBCABKAUSVwoM\r\n            Q29tcGxldGVJbmZvGAUgASgLMkEuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0NUcmlkaXRpb25hbFN0eWxlRXh0Q29tcGxldGVkSW5mbyKKAQok\r\n            UHJvQ1RyaWRpdGlvbmFsU3R5bGVFeHRDb21wbGV0ZWRJbmZvEkEKCUNoYXJJ\r\n            bmZvcxgBIAMoCzIuLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9D\r\n            aGFyU2ltcGxlSW5mbxIPCgdFbnRyeUlkGAIgASgFEg4KBlN1YkNhdBgDIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(ProCTriditionalStyleLevelInfo), ProCTriditionalStyleLevelInfo.Parser, new string[3] { "LevelId", "FirstPass", "HisTopProps" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProCTriditionalStyleEntryInfo), ProCTriditionalStyleEntryInfo.Parser, new string[7] { "Id", "LevelInfos", "TotalProps", "InfinitTopDamage", "StartTime", "ExtInfTopDamage", "ExtRewardRank" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProCTriditionalStyleCompletedInfo), ProCTriditionalStyleCompletedInfo.Parser, new string[2] { "EntryId", "CharInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleBattleStartReq), CTriditionalStyleBattleStartReq.Parser, new string[3] { "EntryId", "LevelId", "InitSecretId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleBattleStartAck), CTriditionalStyleBattleStartAck.Parser, new string[5] { "Result", "EntryId", "LevelId", "InitSecretId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleBattleFinishReq), CTriditionalStyleBattleFinishReq.Parser, new string[4] { "EntryId", "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleBattleFinishAck), CTriditionalStyleBattleFinishAck.Parser, new string[4] { "Result", "EntryId", "LevelId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleRecordGetReq), CTriditionalStyleRecordGetReq.Parser, new string[2] { "EntryId", "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleRecordGetAck), CTriditionalStyleRecordGetAck.Parser, new string[4] { "Result", "EntryId", "UserId", "CompleteInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleExtRecordGetReq), CTriditionalStyleExtRecordGetReq.Parser, new string[3] { "EntryId", "UserId", "SubCat" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CTriditionalStyleExtRecordGetAck), CTriditionalStyleExtRecordGetAck.Parser, new string[5] { "Result", "EntryId", "UserId", "SubCat", "CompleteInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProCTriditionalStyleExtCompletedInfo), ProCTriditionalStyleExtCompletedInfo.Parser, new string[3] { "CharInfos", "EntryId", "SubCat" }, null, null, null)
		}));
	}
}
