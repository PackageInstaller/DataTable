using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowActivityGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowActivityGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQmFja0Zsb3dBY3Rpdml0eUdyb3VwSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iTgojQ29uZmlnRGF0YUJhY2tGbG93QWN0\r\n            aXZpdHlHcm91cEluZm8SCgoCSUQYAiABKAUSGwoTQmFja0Zsb3dBY3Rpdml0\r\n            eUlkcxgDIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowActivityGroupInfo), ConfigDataBackFlowActivityGroupInfo.Parser, new string[2] { "ID", "BackFlowActivityIds" }, null, null, null)
		}));
	}
}
