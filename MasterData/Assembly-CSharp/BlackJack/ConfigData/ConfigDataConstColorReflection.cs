using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataConstColorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataConstColorReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhQ29uc3RDb2xvci5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8iTgoUQ29uZmlnRGF0YUNvbnN0Q29sb3ISCgoCSUQYAiABKAUSCQoB\r\n            UhgDIAEoAhIJCgFHGAQgASgCEgkKAUIYBSABKAISCQoBQRgGIAEoAmIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataConstColor), ConfigDataConstColor.Parser, new string[5] { "ID", "R", "G", "B", "A" }, null, null, null)
		}));
	}
}
