using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BattleInfinitePoiReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleInfinitePoiReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxkYi9iYXR0bGVfaW5maW5pdGVfcG9pLnByb3RvEghwcm90b19kYiJiChhV" + "c2VySW5maW5pdGVQb2lTdGFnZUluZm8SDwoHc3RhZ2VJZBgBIAEoBRIMCgRw" + "YXNzGAIgASgIEhEKCWxhc3RHcmFkZRgDIAEoBRIUCgxsYXN0UGFzc1RpbWUY" + "BCABKAUi0AEKE1VzZXJJbmZpbml0ZVBvaUluZm8SOwoPaW5maW5pdGVQb2lJ" + "bmZvGAEgAygLMiIucHJvdG9fZGIuVXNlckluZmluaXRlUG9pU3RhZ2VJbmZv" + "EhgKEERhaWx5UmV3YXJkQ291bnQYAiABKAUSHgoWR2FpbkNCVDFQYXNzUmV3" + "YXJkVGltZRgDIAEoAxISCgpleHBvcnRfZXhwGAQgASgFEhQKDGV4cG9ydF9s" + "ZXZlbBgFIAEoBRIYChBoYXNfZ2FpbmVkX2xldmVsGAYgAygFQhNaEXB4L3By" + "b3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserInfinitePoiStageInfo), UserInfinitePoiStageInfo.Parser, new string[4] { "StageId", "Pass", "LastGrade", "LastPassTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserInfinitePoiInfo), UserInfinitePoiInfo.Parser, new string[6] { "InfinitePoiInfo", "DailyRewardCount", "GainCBT1PassRewardTime", "ExportExp", "ExportLevel", "HasGainedLevel" }, null, null, null)
		}));
	}
}
