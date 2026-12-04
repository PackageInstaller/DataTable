using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivitySignReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivitySignReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZkYi9hY3Rpdml0eV9zaWduLnByb3RvEghwcm90b19kYiJDChJVc2VyU2ln" + "bkFjdGl2aXRpZXMSLQoJc2lnbkluZm9zGAEgAygLMhoucHJvdG9fZGIuVXNl" + "ckFjdGl2aXR5U2lnbiKfAQoQVXNlckFjdGl2aXR5U2lnbhISCgphY3Rpdml0" + "eUlkGAEgASgFEhYKDnJld2FyZFNpZ25EYXlzGAIgAygFEh8KF2luaXRDdW11" + "bGF0aXZlTG9naW5EYXlzGAMgASgFEhYKDnJlY2hhcmdlSWRMaXN0GAQgAygF" + "EhAKCGRheUNvdW50GAUgASgFEhQKDGxhc3RTaWduVGltZRgGIAEoA0ITWhFw" + "eC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserSignActivities), UserSignActivities.Parser, new string[1] { "SignInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserActivitySign), UserActivitySign.Parser, new string[6] { "ActivityId", "RewardSignDays", "InitCumulativeLoginDays", "RechargeIdList", "DayCount", "LastSignTime" }, null, null, null)
		}));
	}
}
