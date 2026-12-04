using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivityRankReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityRankReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZkYi9hY3Rpdml0eV9yYW5rLnByb3RvEghwcm90b19kYiJJChBBY3Rpdml0" + "eVJhbmtCYXNlEgoKAmlkGAEgASgFEhAKCFJhbmtUeXBlGAIgASgFEhcKD25l" + "eHRSZWZyZXNoVGltZRgDIAEoAyJKChFVc2VyQWN0aXZpdHlSYW5rcxI1ChF1" + "c2VyQWN0aXZpdHlJbmZvcxgBIAMoCzIaLnByb3RvX2RiLlVzZXJBY3Rpdml0" + "eUluZm8iWgoQVXNlckFjdGl2aXR5SW5mbxIKCgJJZBgBIAEoBRISCgpBY3Rp" + "dml0eUlkGAIgASgFEg0KBVNjb3JlGAMgASgDEhcKD05leHRSZWZyZXNoVGlt" + "ZRgEIAEoA0ITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(ActivityRankBase), ActivityRankBase.Parser, new string[3] { "Id", "RankType", "NextRefreshTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityRanks), UserActivityRanks.Parser, new string[1] { "UserActivityInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivityInfo), UserActivityInfo.Parser, new string[4] { "Id", "ActivityId", "Score", "NextRefreshTime" }, null, null, null)
		}));
	}
}
