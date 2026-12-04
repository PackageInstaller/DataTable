using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZtZXNzYWdlL2FjdGl2aXR5LnByb3RvEgtwcm90b19jc21zZxoVb2JqZWN0" + "L2FjdGl2aXR5LnByb3RvIk8KGVNDX05vdGlmeUFsbEFjdGl2aXR5VGFibGUS" + "MgoNYWN0aXZpdHlUYWJsZRgBIAMoCzIbLnByb3RvX29iamVjdC5BY3Rpdml0" + "eVRhYmxlIkwKFlNDX05vdGlmeUFjdGl2aXR5VGFibGUSMgoNYWN0aXZpdHlU" + "YWJsZRgBIAEoCzIbLnByb3RvX29iamVjdC5BY3Rpdml0eVRhYmxlIlAKGFND" + "X05vdGlmeUFsbEFjdGl2aXR5SW5mbxI0ChBhY3Rpdml0eUluZm9MaXN0GAEg" + "AygLMhoucHJvdG9fb2JqZWN0LkFjdGl2aXR5SW5mbyJJChVTQ19Ob3RpZnlB" + "Y3Rpdml0eUluZm8SMAoMYWN0aXZpdHlJbmZvGAEgASgLMhoucHJvdG9fb2Jq" + "ZWN0LkFjdGl2aXR5SW5mbyItChdDU19Mb29rQWN0aXZpdHlSZWRQb2ludBIS" + "CgphY3Rpdml0eUlkGAEgASgFIikKE0NTX0xvb2tBY3Rpdml0eVNob3cSEgoK" + "YWN0aXZpdHlJZBgBIAEoBUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJv" + "dG8z"), new FileDescriptor[1] { ProtoObject.ActivityReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllActivityTable), SC_NotifyAllActivityTable.Parser, new string[1] { "ActivityTable" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyActivityTable), SC_NotifyActivityTable.Parser, new string[1] { "ActivityTable" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllActivityInfo), SC_NotifyAllActivityInfo.Parser, new string[1] { "ActivityInfoList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyActivityInfo), SC_NotifyActivityInfo.Parser, new string[1] { "ActivityInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookActivityRedPoint), CS_LookActivityRedPoint.Parser, new string[1] { "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookActivityShow), CS_LookActivityShow.Parser, new string[1] { "ActivityId" }, null, null, null)
		}));
	}
}
