using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class ActivityBattleLimitDropReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBattleLimitDropReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiNkYi9hY3Rpdml0eV9iYXR0bGVfbGltaXRfZHJvcC5wcm90bxIIcHJvdG9f" + "ZGIaJ29iamVjdC9hY3Rpdml0eV9iYXR0bGVfbGltaXRfZHJvcC5wcm90byKE" + "AgokVXNlckFjdGl2aXR5QmF0dGxlTGltaXRFeHRyYURyb3BJbmZvEm0KGWFj" + "dGl2aXR5X2xpbWl0X2Ryb3BfaW5mb3MYASADKAsySi5wcm90b19kYi5Vc2Vy" + "QWN0aXZpdHlCYXR0bGVMaW1pdEV4dHJhRHJvcEluZm8uQWN0aXZpdHlMaW1p" + "dERyb3BJbmZvc0VudHJ5Gm0KG0FjdGl2aXR5TGltaXREcm9wSW5mb3NFbnRy" + "eRILCgNrZXkYASABKAUSPQoFdmFsdWUYAiABKAsyLi5wcm90b19vYmplY3Qu" + "QWN0aXZpdHlCYXR0bGVMaW1pdEV4dHJhRHJvcEluZm86AjgBQhNaEXB4L3By" + "b3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.ActivityBattleLimitDropReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserActivityBattleLimitExtraDropInfo), UserActivityBattleLimitExtraDropInfo.Parser, new string[1] { "ActivityLimitDropInfos" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
