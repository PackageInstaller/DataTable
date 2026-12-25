using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfSelectedBoxInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfSelectedBoxInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU2VsZlNlbGVjdGVkQm94SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iXwodQ29uZmlnRGF0YVNlbGZTZWxlY3RlZEJveElu\r\n            Zm8SCgoCSUQYAiABKAUSMgoKSW5uZXJJdGVtcxgDIAMoCzIeLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfSelectedBoxInfo), ConfigDataSelfSelectedBoxInfo.Parser, new string[2] { "ID", "InnerItems" }, null, null, null)
		}));
	}
}
