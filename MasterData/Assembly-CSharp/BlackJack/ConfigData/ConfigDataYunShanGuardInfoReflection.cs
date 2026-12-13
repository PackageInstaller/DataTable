using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanGuardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanGuardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhWXVuU2hhbkd1YXJkSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iXAoaQ29uZmlnRGF0YVl1blNoYW5HdWFyZEluZm8SCgoC\r\n            SUQYAiABKAUSDAoEQnVmZhgDIAMoBRIMCgRJY29uGAQgASgJEhYKDkJ1ZmZE\r\n            ZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanGuardInfo), ConfigDataYunShanGuardInfo.Parser, new string[4] { "ID", "Buff", "Icon", "BuffDescStrKey" }, null, null, null)
		}));
	}
}
