using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBanditInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBanditInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChpDb25maWdEYXRhQmFuZGl0SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\n            cHJvdG8idgoUQ29uZmlnRGF0YUJhbmRpdEluZm8SCgoCSUQYAiABKAUSDgoG\n            Q2hhcklkGAMgASgFEgwKBEdvbGQYBCABKAUSDgoGUmFyaXR5GAUgASgFEhQK\n            DEljb25SZXNvdXJjZRgGIAEoCRIOCgZJc0Jvc3MYByABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBanditInfo), ConfigDataBanditInfo.Parser, new string[6] { "ID", "CharId", "Gold", "Rarity", "IconResource", "IsBoss" }, null, null, null)
		}));
	}
}
