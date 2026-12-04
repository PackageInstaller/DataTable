using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityRechargeRebateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityRechargeRebateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiVvYmplY3QvYWN0aXZpdHlfcmVjaGFyZ2VfcmViYXRlLnByb3RvEgxwcm90" + "b19vYmplY3QiPwoSUmVjaGFyZ2VSZWJhdGVJbmZvEhYKDnJlY2hhcmdlX2Nv" + "dW50GAEgAygFEhEKCVJlc2V0VGltZRgCIAEoA0IXWhVweC9wcm90by9wcm90" + "b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(RechargeRebateInfo), RechargeRebateInfo.Parser, new string[2] { "RechargeCount", "ResetTime" }, null, null, null)
		}));
	}
}
