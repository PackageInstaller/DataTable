using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class WeekMonthCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static WeekMonthCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiFvYmplY3Qvd2Vla19tb250aF9jYXJkX2luZm8ucHJvdG8SDHByb3RvX29i" + "amVjdCJeChFXZWVrTW9udGhDYXJkSW5mbxINCgVjYXJJZBgBIAEoBRISCgpy" + "ZWNoYXJnZUlkGAIgASgFEhIKCmV4cGlyZVRpbWUYAyABKAMSEgoKcmV3YXJk" + "VGltZRgEIAEoA0IXWhVweC9wcm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(WeekMonthCardInfo), WeekMonthCardInfo.Parser, new string[4] { "CarId", "RechargeId", "ExpireTime", "RewardTime" }, null, null, null)
		}));
	}
}
