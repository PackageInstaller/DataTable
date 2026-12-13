using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityInteractActionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityInteractActionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQWN0aXZpdHlJbnRlcmFjdEFjdGlvbi5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8idQogQ29uZmlnRGF0YUFjdGl2aXR5SW50ZXJh\r\n            Y3RBY3Rpb24SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRINCgVTb3VuZBgE\r\n            IAEoCRIMCgRUaW1lGAUgASgCEhoKElZhbGlkU3RheUFuaW1hdGlvbhgGIAMo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityInteractAction), ConfigDataActivityInteractAction.Parser, new string[5] { "ID", "Name", "Sound", "Time", "ValidStayAnimation" }, null, null, null)
		}));
	}
}
