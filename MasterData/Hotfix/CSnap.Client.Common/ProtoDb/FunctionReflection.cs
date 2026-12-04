using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class FunctionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FunctionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFkYi9mdW5jdGlvbi5wcm90bxIIcHJvdG9fZGIiPAoNVXNlckZ1bmN0aW9u" + "cxIbChN1c2VyT3BlbmVkRnVuY3Rpb25zGAEgAygFEg4KBnRpcHBlZBgCIAMo" + "BUITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserFunctions), UserFunctions.Parser, new string[2] { "UserOpenedFunctions", "Tipped" }, null, null, null)
		}));
	}
}
