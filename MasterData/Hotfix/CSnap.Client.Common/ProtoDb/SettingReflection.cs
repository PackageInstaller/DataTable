using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class SettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBkYi9zZXR0aW5nLnByb3RvEghwcm90b19kYiJyCgtVc2VyU2V0dGluZxIz" + "CgdzZXR0aW5nGAEgAygLMiIucHJvdG9fZGIuVXNlclNldHRpbmcuU2V0dGlu" + "Z0VudHJ5Gi4KDFNldHRpbmdFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUY" + "AiABKAk6AjgBQhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserSetting), UserSetting.Parser, new string[1] { "Setting" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
