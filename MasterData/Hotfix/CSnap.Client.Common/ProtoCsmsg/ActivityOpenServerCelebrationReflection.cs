using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class ActivityOpenServerCelebrationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityOpenServerCelebrationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ci5tZXNzYWdlL2FjdGl2aXR5X29wZW5fc2VydmVyX2NlbGVicmF0aW9uLnBy" + "b3RvEgtwcm90b19jc21zZyKOAQoRUHJlc2VudENhcmRSZWNvcmQSDQoFaW5k" + "ZXgYASABKAUSCgoCaWQYAiABKAUSEgoKY2FyZEl0ZW1JZBgDIAEoBRIPCgdm" + "cm9tVWlkGAQgASgNEg0KBXRvVWlkGAUgASgNEg0KBWNvdW50GAYgASgFEgwK" + "BHRpbWUYByABKAMSDQoFaXNOZXcYCCABKAgiQgoRQ1NfUHJlc2VudENhcmRS" + "ZXESCgoCaWQYASABKAUSDQoFdG9VaWQYAiABKA0SEgoKY2FyZEl0ZW1JZBgD" + "IAEoBSJHChFTQ19QcmVzZW50Q2FyZFJzcBIPCgdlcnJDb2RlGAEgASgFEg0K" + "BXRvVWlkGAIgASgNEhIKCmNhcmRJdGVtSWQYAyABKAUiGQoXQ1NfR2V0UHJl" + "c2VudFJlY29yZHNSZXEiXQoXU0NfR2V0UHJlc2VudFJlY29yZHNSc3ASEQoJ" + "ZXJyb3JDb2RlGAEgASgFEi8KB3JlY29yZHMYAiADKAsyHi5wcm90b19jc21z" + "Zy5QcmVzZW50Q2FyZFJlY29yZCIpCghDYXJkSW5mbxIOCgZpdGVtSWQYASAB" + "KAUSDQoFY291bnQYAiABKAUiXAoQQWN0aXZpdHlDYXJkSW5mbxIKCgJpZBgB" + "IAEoBRInCghjYXJkSW5mbxgCIAMoCzIVLnByb3RvX2NzbXNnLkNhcmRJbmZv" + "EhMKC1Jld2FyZENvdW50GAMgASgFIlwKFFVzZXJBY3Rpdml0eUNhcmRJbmZv" + "EgsKA3VpZBgBIAEoDRI3ChBhY3Rpdml0eUNhcmRJbmZvGAIgAygLMh0ucHJv" + "dG9fY3Ntc2cuQWN0aXZpdHlDYXJkSW5mbyInChdDU19RdWVyeVVzZXJDYXJk" + "SW5mb1JlcRIMCgR1aWRzGAEgAygNImsKF1NDX1F1ZXJ5VXNlckNhcmRJbmZv" + "UnNwEg8KB2VyckNvZGUYASABKAUSPwoUdXNlckFjdGl2aXR5Q2FyZEluZm8Y" + "AiADKAsyIS5wcm90b19jc21zZy5Vc2VyQWN0aXZpdHlDYXJkSW5mbyJYChVT" + "Q19Vc2VyQ2FyZEluZm9Ob3RpZnkSPwoUdXNlckFjdGl2aXR5Q2FyZEluZm8Y" + "AiABKAsyIS5wcm90b19jc21zZy5Vc2VyQWN0aXZpdHlDYXJkSW5mbyIpChtD" + "U19HYWluQ29sbGVjdENhcmRSZXdhcmRSZXESCgoCaWQYASABKAUisgEKG1ND" + "X0dhaW5Db2xsZWN0Q2FyZFJld2FyZFJzcBIPCgdlcnJDb2RlGAEgASgFEgoK" + "AmlkGAIgASgFEkYKB2l0ZW1NYXAYAyADKAsyNS5wcm90b19jc21zZy5TQ19H" + "YWluQ29sbGVjdENhcmRSZXdhcmRSc3AuSXRlbU1hcEVudHJ5Gi4KDEl0ZW1N" + "YXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgBIikKF0NT" + "X1NldFByZXNlbnRSZWNvcmRzUmVxEg4KBmluZGV4cxgBIAMoBSI6ChdTQ19T" + "ZXRQcmVzZW50UmVjb3Jkc1JzcBIPCgdlcnJDb2RlGAEgASgFEg4KBmluZGV4" + "cxgCIAMoBUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[15]
		{
			new GeneratedClrTypeInfo(typeof(PresentCardRecord), PresentCardRecord.Parser, new string[8] { "Index", "Id", "CardItemId", "FromUid", "ToUid", "Count", "Time", "IsNew" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PresentCardReq), CS_PresentCardReq.Parser, new string[3] { "Id", "ToUid", "CardItemId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PresentCardRsp), SC_PresentCardRsp.Parser, new string[3] { "ErrCode", "ToUid", "CardItemId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetPresentRecordsReq), CS_GetPresentRecordsReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetPresentRecordsRsp), SC_GetPresentRecordsRsp.Parser, new string[2] { "ErrorCode", "Records" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CardInfo), CardInfo.Parser, new string[2] { "ItemId", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCardInfo), ActivityCardInfo.Parser, new string[3] { "Id", "CardInfo", "RewardCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityCardInfo), UserActivityCardInfo.Parser, new string[2] { "Uid", "ActivityCardInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_QueryUserCardInfoReq), CS_QueryUserCardInfoReq.Parser, new string[1] { "Uids" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryUserCardInfoRsp), SC_QueryUserCardInfoRsp.Parser, new string[2] { "ErrCode", "UserActivityCardInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UserCardInfoNotify), SC_UserCardInfoNotify.Parser, new string[1] { "UserActivityCardInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainCollectCardRewardReq), CS_GainCollectCardRewardReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainCollectCardRewardRsp), SC_GainCollectCardRewardRsp.Parser, new string[3] { "ErrCode", "Id", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_SetPresentRecordsReq), CS_SetPresentRecordsReq.Parser, new string[1] { "Indexs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SetPresentRecordsRsp), SC_SetPresentRecordsRsp.Parser, new string[2] { "ErrCode", "Indexs" }, null, null, null)
		}));
	}
}
