using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityOnlineRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityOnlineRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiNvYmplY3QvYWN0aXZpdHlfb25saW5lX3Jld2FyZC5wcm90bxIMcHJvdG9f" + "b2JqZWN0IncKEE9ubGluZVJld2FyZEluZm8SEgoKYWN0aXZpdHlJZBgBIAEo" + "BRIWCg5hY2N1bXVsYXRlVGltZRgCIAEoAxIRCgliZWdpblRpbWUYAyABKAMS" + "EQoJcmVzZXRUaW1lGAQgASgDEhEKCWhhc0dhaW5JZBgFIAMoBUIXWhVweC9w" + "cm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(OnlineRewardInfo), OnlineRewardInfo.Parser, new string[5] { "ActivityId", "AccumulateTime", "BeginTime", "ResetTime", "HasGainId" }, null, null, null)
		}));
	}
}
