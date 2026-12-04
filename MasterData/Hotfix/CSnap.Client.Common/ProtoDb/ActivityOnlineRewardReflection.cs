using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivityOnlineRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityOnlineRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch9kYi9hY3Rpdml0eV9vbmxpbmVfcmV3YXJkLnByb3RvEghwcm90b19kYiJM" + "ChhVc2VyQWN0aXZpdHlPbmxpbmVSZXdhcmQSMAoMcmV3YXJkX2luZm9zGAEg" + "AygLMhoucHJvdG9fZGIuT25saW5lUmV3YXJkSW5mbyJ3ChBPbmxpbmVSZXdh" + "cmRJbmZvEhIKCmFjdGl2aXR5SWQYASABKAUSFgoOYWNjdW11bGF0ZVRpbWUY" + "AiABKAMSEQoJYmVnaW5UaW1lGAMgASgDEhEKCXJlc2V0VGltZRgEIAEoAxIR" + "CgloYXNHYWluSWQYBSADKAVCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3Rv" + "Mw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserActivityOnlineReward), UserActivityOnlineReward.Parser, new string[1] { "RewardInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OnlineRewardInfo), OnlineRewardInfo.Parser, new string[5] { "ActivityId", "AccumulateTime", "BeginTime", "ResetTime", "HasGainId" }, null, null, null)
		}));
	}
}
