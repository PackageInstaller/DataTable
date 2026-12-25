using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveHotSpringCharIdReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveHotSpringCharIdReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRmVzdGl2ZUhvdFNwcmluZ0NoYXJJZC5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iXwogQ29uZmlnRGF0YUZlc3RpdmVIb3RTcHJp\r\n            bmdDaGFySWQSCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEhAKCERpYWxn\r\n            b3VlGAQgASgFEg0KBVNwQW5pGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveHotSpringCharId), ConfigDataFestiveHotSpringCharId.Parser, new string[4] { "ID", "CharId", "Dialgoue", "SpAni" }, null, null, null)
		}));
	}
}
