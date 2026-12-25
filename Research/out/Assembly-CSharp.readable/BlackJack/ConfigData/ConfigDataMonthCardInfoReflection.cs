using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMonthCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMonthCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhTW9udGhDYXJkSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i/gEKF0NvbmZpZ0RhdGFNb250aENhcmRJbmZvEgoKAklEGAIg\r\n            ASgFEgwKBE5hbWUYAyABKAkSMQoJTmVlZEl0ZW1zGAQgAygLMh4uQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SFgoORGFpbHlNaXNzaW9uSWQYBSAB\r\n            KAUSQQoORWZmZWN0SW5mb0xpc3QYBiADKAsyKS5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Nb250aENhcmRFZmZlY3RJbmZvEg0KBVNwaW5lGAcgASgJEhIKCkRl\r\n            c2NTdHJLZXkYCCABKAkSGAoQU2ltcGxlRGVzY1N0cktleRgJIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMonthCardInfo), ConfigDataMonthCardInfo.Parser, new string[8] { "ID", "Name", "NeedItems", "DailyMissionId", "EffectInfoList", "Spine", "DescStrKey", "SimpleDescStrKey" }, null, null, null)
		}));
	}
}
