using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEightDiagramAssistInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEightDiagramAssistInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRWlnaHREaWFncmFtQXNzaXN0SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iWgogQ29uZmlnRGF0YUVpZ2h0RGlhZ3JhbUFz\r\n            c2lzdEluZm8SCgoCSUQYAiABKAUSFQoNTm9ybWFsQnVmTGlzdBgDIAMoBRIT\r\n            CgtIYXJkQnVmTGlzdBgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEightDiagramAssistInfo), ConfigDataEightDiagramAssistInfo.Parser, new string[3] { "ID", "NormalBufList", "HardBufList" }, null, null, null)
		}));
	}
}
