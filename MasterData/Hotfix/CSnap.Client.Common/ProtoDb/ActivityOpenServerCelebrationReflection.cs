using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivityOpenServerCelebrationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityOpenServerCelebrationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CilkYi9hY3Rpdml0eV9vcGVuX3NlcnZlcl9jZWxlYnJhdGlvbi5wcm90bxII" + "cHJvdG9fZGIiKQoIQ2FyZEluZm8SDgoGaXRlbUlkGAEgASgFEg0KBWNvdW50" + "GAIgASgFIlkKEEFjdGl2aXR5Q2FyZEluZm8SCgoCaWQYASABKAUSJAoIY2Fy" + "ZEluZm8YAiADKAsyEi5wcm90b19kYi5DYXJkSW5mbxITCgtSZXdhcmRDb3Vu" + "dBgDIAEoBSJZChRVc2VyQWN0aXZpdHlDYXJkSW5mbxILCgN1aWQYASABKA0S" + "NAoQYWN0aXZpdHlDYXJkSW5mbxgCIAMoCzIaLnByb3RvX2RiLkFjdGl2aXR5" + "Q2FyZEluZm8iigEKEVByZXNlbnRDYXJkUmVjb3JkEg0KBWluZGV4GAEgASgF" + "EgoKAmlkGAIgASgFEg4KBml0ZW1JZBgDIAEoBRIPCgdmcm9tVWlkGAQgASgN" + "Eg0KBXRvVWlkGAUgASgNEg0KBWNvdW50GAYgASgFEgwKBHRpbWUYByABKAMS" + "DQoFaXNOZXcYCCABKAgikwEKIVVzZXJBY3Rpdml0eU9wZW5TZXJ2ZXJDZWxl" + "YnJhdGlvbhI8ChR1c2VyQWN0aXZpdHlDYXJkSW5mbxgBIAEoCzIeLnByb3Rv" + "X2RiLlVzZXJBY3Rpdml0eUNhcmRJbmZvEjAKC1ByZXNlbnRMaXN0GAIgAygL" + "MhsucHJvdG9fZGIuUHJlc2VudENhcmRSZWNvcmRCE1oRcHgvcHJvdG8vcHJv" + "dG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(CardInfo), CardInfo.Parser, new string[2] { "ItemId", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityCardInfo), ActivityCardInfo.Parser, new string[3] { "Id", "CardInfo", "RewardCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityCardInfo), UserActivityCardInfo.Parser, new string[2] { "Uid", "ActivityCardInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PresentCardRecord), PresentCardRecord.Parser, new string[8] { "Index", "Id", "ItemId", "FromUid", "ToUid", "Count", "Time", "IsNew" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityOpenServerCelebration), UserActivityOpenServerCelebration.Parser, new string[2] { "UserActivityCardInfo", "PresentList" }, null, null, null)
		}));
	}
}
