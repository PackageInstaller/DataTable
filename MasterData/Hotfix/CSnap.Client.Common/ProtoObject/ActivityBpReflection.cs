using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityBpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBpReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhvYmplY3QvYWN0aXZpdHlfYnAucHJvdG8SDHByb3RvX29iamVjdCJDCg5B" + "Y3Rpdml0eUJwSW5mbxIMCgRicElkGAEgASgFEhYKDmhhc0dhaW5lZExldmVs" + "GAIgAygFEgsKA293bhgDIAEoCCKLAQoPQWN0aXZpdHlCcEluZm9zEhIKCmFj" + "dGl2aXR5SWQYASABKAUSDQoFbGV2ZWwYAiABKAUSCwoDZXhwGAMgASgFEhkK" + "EWFjY3VtdWxhdGVXZWVrRXhwGAQgASgFEi0KB2JwSW5mb3MYBSADKAsyHC5w" + "cm90b19vYmplY3QuQWN0aXZpdHlCcEluZm9CF1oVcHgvcHJvdG8vcHJvdG9f" + "b2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ActivityBpInfo), ActivityBpInfo.Parser, new string[3] { "BpId", "HasGainedLevel", "Own" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityBpInfos), ActivityBpInfos.Parser, new string[5] { "ActivityId", "Level", "Exp", "AccumulateWeekExp", "BpInfos" }, null, null, null)
		}));
	}
}
