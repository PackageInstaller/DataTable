using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivityOnlineRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityOnlineRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiRtZXNzYWdlL2FjdGl2aXR5X29ubGluZV9yZXdhcmQucHJvdG8SC3Byb3Rv" + "X2NzbXNnGiNvYmplY3QvYWN0aXZpdHlfb25saW5lX3Jld2FyZC5wcm90byJI" + "ChdTQ19PbmxpbmVBY3Rpdml0aWVzSW5mbxItCgVpbmZvcxgBIAMoCzIeLnBy" + "b3RvX29iamVjdC5PbmxpbmVSZXdhcmRJbmZvIjsKE0NTX0dhaW5PbmxpbmVS" + "ZXdhcmQSEgoKYWN0aXZpdHlJZBgBIAEoBRIQCghyZXdhcmRJZBgCIAEoBSK+" + "AQoTU0NfR2Fpbk9ubGluZVJld2FyZBISCgphY3Rpdml0eUlkGAEgASgFEhAK" + "CHJld2FyZElkGAIgAygFEj4KB2l0ZW1NYXAYAyADKAsyLS5wcm90b19jc21z" + "Zy5TQ19HYWluT25saW5lUmV3YXJkLkl0ZW1NYXBFbnRyeRIRCgllcnJvckNv" + "ZGUYBCABKAUaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1" + "ZRgCIAEoAzoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.ActivityOnlineRewardReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(SC_OnlineActivitiesInfo), SC_OnlineActivitiesInfo.Parser, new string[1] { "Infos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainOnlineReward), CS_GainOnlineReward.Parser, new string[2] { "ActivityId", "RewardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainOnlineReward), SC_GainOnlineReward.Parser, new string[4] { "ActivityId", "RewardId", "ItemMap", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
