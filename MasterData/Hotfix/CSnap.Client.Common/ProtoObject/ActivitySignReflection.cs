using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivitySignReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivitySignReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpvYmplY3QvYWN0aXZpdHlfc2lnbi5wcm90bxIMcHJvdG9fb2JqZWN0IokB" + "ChBVc2VyQWN0aXZpdHlTaWduEhIKCmFjdGl2aXR5SWQYASABKAUSFgoOcmV3" + "YXJkU2lnbkRheXMYAiADKAUSHwoXaW5pdEN1bXVsYXRpdmVMb2dpbkRheXMY" + "AyABKAUSFgoOcmVjaGFyZ2VJZExpc3QYBCADKAUSEAoIZGF5Q291bnQYBSAB" + "KAVCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserActivitySign), UserActivitySign.Parser, new string[5] { "ActivityId", "RewardSignDays", "InitCumulativeLoginDays", "RechargeIdList", "DayCount" }, null, null, null)
		}));
	}
}
