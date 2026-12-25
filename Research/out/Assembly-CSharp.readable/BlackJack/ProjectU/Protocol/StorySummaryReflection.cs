using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class StorySummaryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static StorySummaryReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJTdG9yeVN1bW1hcnkucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIkUKH1N0b3J5U3VtbWFyeUNhdGFM\r\n            b2dSZXdhcmRHZXRSZXESEQoJQ2F0YUxvZ0lkGAIgASgFEg8KB1BlcmNlbnQY\r\n            AyABKAUikwEKH1N0b3J5U3VtbWFyeUNhdGFMb2dSZXdhcmRHZXRBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEhEKCUNhdGFMb2dJZBgCIAEoBRIPCgdQZXJjZW50GAMg\r\n            ASgFEjwKB1Jld2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQmFnSXRlbUluZm8iKgoXU3RvcnlTdW1tYXJ5SXRlbURhdGFS\r\n            ZXESDwoHRW50cnlJZBgCIAEoBSKLAQoXU3RvcnlTdW1tYXJ5SXRlbURhdGFB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEg8KB0VudHJ5SWQYAiABKAUSTwoJSXRlbUlu\r\n            Zm9zGAMgAygLMjwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1N0\r\n            b3J5U3VtbWFyeUl0ZW1PZkNsaWVudEluZm8ibAoZU3RvcnlTdW1tYXJ5SXRl\r\n            bUNoYW5nZU50ZhJPCglJdGVtSW5mb3MYASADKAsyPC5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvU3RvcnlTdW1tYXJ5SXRlbU9mQ2xpZW50SW5m\r\n            byJUCh5Qcm9TdG9yeVN1bW1hcnlTcGVjaWFsSXRlbUluZm8SDgoGSXRlbUlk\r\n            GAEgASgFEhEKCVRvdGFsTnVtcxgCIAEoBRIPCgdHb3ROdW1zGAMgASgFIrUB\r\n            Ch9Qcm9TdG9yeVN1bW1hcnlJdGVtT2ZDbGllbnRJbmZvEg4KBkl0ZW1JZBgB\r\n            IAEoBRJVChBTcGVjaWFsSXRlbUluZm9zGAIgAygLMjsuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb1N0b3J5U3VtbWFyeVNwZWNpYWxJdGVtSW5m\r\n            bxITCgtMZXZlbFRvdGFscxgDIAEoBRIWCg5Db21wbGV0ZUxldmVscxgEIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(StorySummaryCataLogRewardGetReq), StorySummaryCataLogRewardGetReq.Parser, new string[2] { "CataLogId", "Percent" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StorySummaryCataLogRewardGetAck), StorySummaryCataLogRewardGetAck.Parser, new string[4] { "Result", "CataLogId", "Percent", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StorySummaryItemDataReq), StorySummaryItemDataReq.Parser, new string[1] { "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StorySummaryItemDataAck), StorySummaryItemDataAck.Parser, new string[3] { "Result", "EntryId", "ItemInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StorySummaryItemChangeNtf), StorySummaryItemChangeNtf.Parser, new string[1] { "ItemInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProStorySummarySpecialItemInfo), ProStorySummarySpecialItemInfo.Parser, new string[3] { "ItemId", "TotalNums", "GotNums" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProStorySummaryItemOfClientInfo), ProStorySummaryItemOfClientInfo.Parser, new string[4] { "ItemId", "SpecialItemInfos", "LevelTotals", "CompleteLevels" }, null, null, null)
		}));
	}
}
