using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivityBattleLimitDropReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBattleLimitDropReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CihtZXNzYWdlL2FjdGl2aXR5X2JhdHRsZV9saW1pdF9kcm9wLnByb3RvEgtw" + "cm90b19jc21zZxonb2JqZWN0L2FjdGl2aXR5X2JhdHRsZV9saW1pdF9kcm9w" + "LnByb3RvIoUCCiNTQ19Ob3RpZnlBbGxBY3Rpdml0eUJhdHRsZUxpbWl0RHJv" + "cBJvChlhY3Rpdml0eV9saW1pdF9kcm9wX2luZm9zGAEgAygLMkwucHJvdG9f" + "Y3Ntc2cuU0NfTm90aWZ5QWxsQWN0aXZpdHlCYXR0bGVMaW1pdERyb3AuQWN0" + "aXZpdHlMaW1pdERyb3BJbmZvc0VudHJ5Gm0KG0FjdGl2aXR5TGltaXREcm9w" + "SW5mb3NFbnRyeRILCgNrZXkYASABKAUSPQoFdmFsdWUYAiABKAsyLi5wcm90" + "b19vYmplY3QuQWN0aXZpdHlCYXR0bGVMaW1pdEV4dHJhRHJvcEluZm86AjgB" + "QhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.ActivityBattleLimitDropReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllActivityBattleLimitDrop), SC_NotifyAllActivityBattleLimitDrop.Parser, new string[1] { "ActivityLimitDropInfos" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
