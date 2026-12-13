using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAchievementShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAchievementShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQWNoaWV2ZW1lbnRTaG93SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iWgodQ29uZmlnRGF0YUFjaGlldmVtZW50U2hvd0lu\r\n            Zm8SCgoCSUQYAiABKAUSGQoRRGVzY3JpcHRpb25TdHJLZXkYAyABKAkSEgoK\r\n            TmFtZVN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAchievementShowInfo), ConfigDataAchievementShowInfo.Parser, new string[3] { "ID", "DescriptionStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
