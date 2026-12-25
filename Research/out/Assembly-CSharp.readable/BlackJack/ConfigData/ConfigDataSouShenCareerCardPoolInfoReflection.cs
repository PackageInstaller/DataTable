using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCareerCardPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCareerCardPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291U2hlbkNhcmVlckNhcmRQb29sSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iRQojQ29uZmlnRGF0YVNvdVNoZW5DYXJl\r\n            ZXJDYXJkUG9vbEluZm8SCgoCSUQYAiABKAUSEgoKQ2FyZFBvb2xJZBgDIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCareerCardPoolInfo), ConfigDataSouShenCareerCardPoolInfo.Parser, new string[2] { "ID", "CardPoolId" }, null, null, null)
		}));
	}
}
