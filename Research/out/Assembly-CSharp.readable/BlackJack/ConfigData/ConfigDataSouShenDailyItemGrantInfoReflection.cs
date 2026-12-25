using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenDailyItemGrantInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenDailyItemGrantInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291U2hlbkRhaWx5SXRlbUdyYW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iRQojQ29uZmlnRGF0YVNvdVNoZW5EYWls\r\n            eUl0ZW1HcmFudEluZm8SCgoCSUQYAiABKAUSEgoKWWFvQ2hlbk51bRgDIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenDailyItemGrantInfo), ConfigDataSouShenDailyItemGrantInfo.Parser, new string[2] { "ID", "YaoChenNum" }, null, null, null)
		}));
	}
}
