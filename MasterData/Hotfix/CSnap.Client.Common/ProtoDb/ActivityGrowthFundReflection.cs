using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ActivityGrowthFundReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityGrowthFundReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1kYi9hY3Rpdml0eV9ncm93dGhfZnVuZC5wcm90bxIIcHJvdG9fZGIiLQoa" + "VXNlckFjdGl2aXR5R3Jvd3RoRnVuZEluZm8SDwoHQnV5VGltZRgBIAEoA0IT" + "WhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserActivityGrowthFundInfo), UserActivityGrowthFundInfo.Parser, new string[1] { "BuyTime" }, null, null, null)
		}));
	}
}
