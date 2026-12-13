using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ActivityCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJBY3Rpdml0eUNhbXAucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIiwKFkFjdGl2aXR5Q2FtcExldmVs\r\n            VXBSZXESEgoKQWN0aXZpdHlJZBgBIAEoBSJ6ChZBY3Rpdml0eUNhbXBMZXZl\r\n            bFVwQWNrEg4KBlJlc3VsdBgBIAEoBRISCgpBY3Rpdml0eUlkGAIgASgFEjwK\r\n            B1Jld2FyZHMYAyADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wu\r\n            UHJvQmFnSXRlbUluZm8iZgoWQWN0aXZpdHlDYW1wT3BlcmF0ZVJlcRJMCg1P\r\n            cGVyYXRpb25JbmZvGAEgASgLMjUuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0FjdGl2aXR5T3BlcmF0aW9uSW5mbyK0AQoWQWN0aXZpdHlDYW1w\r\n            T3BlcmF0ZUFjaxIOCgZSZXN1bHQYASABKAUSTAoNT3BlcmF0aW9uSW5mbxgC\r\n            IAEoCzI1LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9BY3Rpdml0\r\n            eU9wZXJhdGlvbkluZm8SPAoHUmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyIxChtBY3Rpdml0eVBs\r\n            YXlDYW1wVGltZWxpbmVSZXESEgoKVGltZWxpbmVJZBgBIAEoBSJBChtBY3Rp\r\n            dml0eVBsYXlDYW1wVGltZWxpbmVBY2sSDgoGUmVzdWx0GAEgASgFEhIKClRp\r\n            bWVsaW5lSWQYAiABKAUirAEKHkFjdGl2aXR5Q2FtcE9wZXJhdGVDb21wbGV0\r\n            ZU50ZhJMCg1PcGVyYXRpb25JbmZvGAEgASgLMjUuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0FjdGl2aXR5T3BlcmF0aW9uSW5mbxI8CgdSZXdh\r\n            cmRzGAIgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            Z0l0ZW1JbmZvIj4KJkFjdGl2aXR5Q2FtcFJlY2VpdmVDb2xsZWN0aW9uUmV3\r\n            YXJkUmVxEhQKDENvbGxlY3Rpb25JZBgBIAEoBSKMAQomQWN0aXZpdHlDYW1w\r\n            UmVjZWl2ZUNvbGxlY3Rpb25SZXdhcmRBY2sSDgoGUmVzdWx0GAEgASgFEhQK\r\n            DENvbGxlY3Rpb25JZBgCIAEoBRI8CgdSZXdhcmRzGAMgAygLMisuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvIlQKE1Byb0Fj\r\n            dGl2aXR5Q2FtcEluZm8SCgoCSWQYASABKAUSDQoFTGV2ZWwYAiABKAUSCwoD\r\n            RXhwGAMgASgFEhUKDUxhc3RMZXZlbFJhbmsYBCABKAUiWgoYUHJvQWN0aXZp\r\n            dHlPcGVyYXRpb25JbmZvEhMKC09wZXJhdGlvbklkGAEgASgFEhQKDENoYXJJ\r\n            bkNhbXBJZBgCIAEoBRITCgtTZWxlY3RJbmRleBgDIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[11]
		{
			new GeneratedClrTypeInfo(typeof(ActivityCampLevelUpReq), ActivityCampLevelUpReq.Parser, new string[1] { "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampLevelUpAck), ActivityCampLevelUpAck.Parser, new string[3] { "Result", "ActivityId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampOperateReq), ActivityCampOperateReq.Parser, new string[1] { "OperationInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampOperateAck), ActivityCampOperateAck.Parser, new string[3] { "Result", "OperationInfo", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityPlayCampTimelineReq), ActivityPlayCampTimelineReq.Parser, new string[1] { "TimelineId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityPlayCampTimelineAck), ActivityPlayCampTimelineAck.Parser, new string[2] { "Result", "TimelineId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampOperateCompleteNtf), ActivityCampOperateCompleteNtf.Parser, new string[2] { "OperationInfo", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampReceiveCollectionRewardReq), ActivityCampReceiveCollectionRewardReq.Parser, new string[1] { "CollectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCampReceiveCollectionRewardAck), ActivityCampReceiveCollectionRewardAck.Parser, new string[3] { "Result", "CollectionId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProActivityCampInfo), ProActivityCampInfo.Parser, new string[4] { "Id", "Level", "Exp", "LastLevelRank" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProActivityOperationInfo), ProActivityOperationInfo.Parser, new string[3] { "OperationId", "CharInCampId", "SelectIndex" }, null, null, null)
		}));
	}
}
