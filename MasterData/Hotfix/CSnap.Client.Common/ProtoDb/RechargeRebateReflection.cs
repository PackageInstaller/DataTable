using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class RechargeRebateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RechargeRebateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhkYi9yZWNoYXJnZV9yZWJhdGUucHJvdG8SCHByb3RvX2RiIkQKFlVzZXJS" + "ZWNoYXJnZVJlYmF0ZUluZm8SFwoPcGFpZFJlY2hhcmdlSWRzGAEgAygFEhEK" + "CXJlc2V0VGltZRgCIAEoA0ITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserRechargeRebateInfo), UserRechargeRebateInfo.Parser, new string[2] { "PaidRechargeIds", "ResetTime" }, null, null, null)
		}));
	}
}
