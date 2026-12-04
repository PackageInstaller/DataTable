using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityBattleLimitDropReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBattleLimitDropReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CidvYmplY3QvYWN0aXZpdHlfYmF0dGxlX2xpbWl0X2Ryb3AucHJvdG8SDHBy" + "b3RvX29iamVjdCI4ChlVQmF0dGxlTGltaXRFeHRyYURyb3BJbmZvEg0KBWNv" + "dW50GAEgASgFEgwKBHRpbWUYAiABKAMi4AEKIEFjdGl2aXR5QmF0dGxlTGlt" + "aXRFeHRyYURyb3BJbmZvElwKEGxpbWl0X2Ryb3BfaW5mb3MYASADKAsyQi5w" + "cm90b19vYmplY3QuQWN0aXZpdHlCYXR0bGVMaW1pdEV4dHJhRHJvcEluZm8u" + "TGltaXREcm9wSW5mb3NFbnRyeRpeChNMaW1pdERyb3BJbmZvc0VudHJ5EgsK" + "A2tleRgBIAEoBRI2CgV2YWx1ZRgCIAEoCzInLnByb3RvX29iamVjdC5VQmF0" + "dGxlTGltaXRFeHRyYURyb3BJbmZvOgI4AUIXWhVweC9wcm90by9wcm90b19v" + "YmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UBattleLimitExtraDropInfo), UBattleLimitExtraDropInfo.Parser, new string[2] { "Count", "Time" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityBattleLimitExtraDropInfo), ActivityBattleLimitExtraDropInfo.Parser, new string[1] { "LimitDropInfos" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
