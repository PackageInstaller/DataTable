using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbyssReappearUpCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbyssReappearUpCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQWJ5c3NSZWFwcGVhclVwQ2hhcmFjdGVySW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iVAomQ29uZmlnRGF0YUFieXNzUmVh\r\n            cHBlYXJVcENoYXJhY3RlckluZm8SCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMg\r\n            ASgFEg4KBkJ1ZklkcxgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbyssReappearUpCharacterInfo), ConfigDataAbyssReappearUpCharacterInfo.Parser, new string[3] { "ID", "CharId", "BufIds" }, null, null, null)
		}));
	}
}
