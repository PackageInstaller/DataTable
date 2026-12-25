using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class HotSpringReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static HotSpringReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9Ib3RTcHJpbmcucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIigKFUhvdFNwcmluZ1N0YXJ0R2FtZVJl\r\n            cRIPCgdMZXZlbElkGAEgASgFImYKFUhvdFNwcmluZ1N0YXJ0R2FtZUFjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEoBRIXCg9TdGFydFJhbmRv\r\n            bVNlZWQYAyABKAUSEwoLUmFuZG9tUm9sZXMYBCADKAUijgEKHFByb0hvdFNw\r\n            cmluZ1JvbGVJbnRlcmFjdEluZm8SDgoGUm9sZUlkGAEgASgFEhIKCkhlYXJ0\r\n            Q291bnQYAiABKAUSFwoPRmluaXNoV2lzaENvdW50GAMgASgFEiAKGEZpbmlz\r\n            aFRpbWVMaW1pdFdpc2hDb3VudBgEIAEoBRIPCgdGZWVsaW5nGAUgASgFInwK\r\n            HVByb0hvdFNwcmluZ0dhbWVTdGF0aXN0aWNJbmZvEg0KBVNjb3JlGAEgASgF\r\n            EkwKCVJvbGVJbmZvcxgCIAMoCzI5LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9Ib3RTcHJpbmdSb2xlSW50ZXJhY3RJbmZvIpEBChZIb3RTcHJp\r\n            bmdGaW5pc2hHYW1lUmVxEg8KB0xldmVsSWQYASABKAUSFwoPU3RhcnRSYW5k\r\n            b21TZWVkGAIgASgFEk0KCVN0YXRpc3RpYxgDIAEoCzI6LkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9Ib3RTcHJpbmdHYW1lU3RhdGlzdGljSW5m\r\n            byKIAQoWSG90U3ByaW5nRmluaXNoR2FtZUFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DwoHTGV2ZWxJZBgCIAEoBRJNCglTdGF0aXN0aWMYAyABKAsyOi5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvSG90U3ByaW5nR2FtZVN0YXRpc3Rp\r\n            Y0luZm8iGAoWSG90U3ByaW5nQ2FuY2VsR2FtZVJlcSIoChZIb3RTcHJpbmdD\r\n            YW5jZWxHYW1lQWNrEg4KBlJlc3VsdBgBIAEoBSJBCiBIb3RTcHJpbmdHZXRS\r\n            b2xlRmVlbGluZ1Jld2FyZFJlcRIOCgZSb2xlSWQYASABKAUSDQoFSW5kZXgY\r\n            AiABKAUijwEKIEhvdFNwcmluZ0dldFJvbGVGZWVsaW5nUmV3YXJkQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRIOCgZSb2xlSWQYAiABKAUSDQoFSW5kZXgYAyABKAUS\r\n            PAoHUmV3YXJkcxgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9CYWdJdGVtSW5mbyJIChlQcm9Ib3RTcHJpbmdCcm9hZGNhc3RJbmZv\r\n            Eg4KBlVzZXJJZBgBIAEoCRIMCgROYW1lGAIgASgJEg0KBVNjb3JlGAMgASgF\r\n            Ih4KHEhvdFNwcmluZ0dldEJyb2FkY2FzdEluZm9SZXEidQocSG90U3ByaW5n\r\n            R2V0QnJvYWRjYXN0SW5mb0FjaxIOCgZSZXN1bHQYASABKAUSRQoFSW5mb3MY\r\n            AiADKAsyNi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvSG90U3By\r\n            aW5nQnJvYWRjYXN0SW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(HotSpringStartGameReq), HotSpringStartGameReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringStartGameAck), HotSpringStartGameAck.Parser, new string[4] { "Result", "LevelId", "StartRandomSeed", "RandomRoles" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProHotSpringRoleInteractInfo), ProHotSpringRoleInteractInfo.Parser, new string[5] { "RoleId", "HeartCount", "FinishWishCount", "FinishTimeLimitWishCount", "Feeling" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProHotSpringGameStatisticInfo), ProHotSpringGameStatisticInfo.Parser, new string[2] { "Score", "RoleInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringFinishGameReq), HotSpringFinishGameReq.Parser, new string[3] { "LevelId", "StartRandomSeed", "Statistic" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringFinishGameAck), HotSpringFinishGameAck.Parser, new string[3] { "Result", "LevelId", "Statistic" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringCancelGameReq), HotSpringCancelGameReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringCancelGameAck), HotSpringCancelGameAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringGetRoleFeelingRewardReq), HotSpringGetRoleFeelingRewardReq.Parser, new string[2] { "RoleId", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringGetRoleFeelingRewardAck), HotSpringGetRoleFeelingRewardAck.Parser, new string[4] { "Result", "RoleId", "Index", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProHotSpringBroadcastInfo), ProHotSpringBroadcastInfo.Parser, new string[3] { "UserId", "Name", "Score" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringGetBroadcastInfoReq), HotSpringGetBroadcastInfoReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HotSpringGetBroadcastInfoAck), HotSpringGetBroadcastInfoAck.Parser, new string[2] { "Result", "Infos" }, null, null, null)
		}));
	}
}
