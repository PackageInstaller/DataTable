using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryEventParamsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryEventParamsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlFdmVudFBhcmFtcy5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iYwojQ29uZmlnRGF0YUNlbGVicmlmeVN0\n            b3J5RXZlbnRQYXJhbXMSCgoCSUQYAiABKAUSMAoGUGFyYW1zGAMgAygLMiAu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXZlbnRQYXJhbWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryEventParams), ConfigDataCelebrifyStoryEventParams.Parser, new string[2] { "ID", "Params" }, null, null, null)
		}));
	}
}
