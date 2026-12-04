using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleSurvivalReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSurvivalReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1tZXNzYWdlL2JhdHRsZV9zdXJ2aXZhbC5wcm90bxILcHJvdG9fY3Ntc2ca" + "HG9iamVjdC9iYXR0bGVfc3Vydml2YWwucHJvdG8iVwoTU0NfVXNlclN1cnZp" + "dmFsSW5mbxJAChNsZXZlbF9zdXJ2aXZhbF9pbmZvGAEgAygLMiMucHJvdG9f" + "b2JqZWN0LlVzZXJTdXJ2aXZhbExldmVsSW5mb0IWWhRweC9wcm90by9wcm90" + "b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.BattleSurvivalReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SC_UserSurvivalInfo), SC_UserSurvivalInfo.Parser, new string[1] { "LevelSurvivalInfo" }, null, null, null)
		}));
	}
}
