using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaAnniversaryNewsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaAnniversaryNewsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVW5yZWFsU2VhQW5uaXZlcnNhcnlOZXdzSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iqgEKJkNvbmZpZ0RhdGFVbnJlYWxT\r\n            ZWFBbm5pdmVyc2FyeU5ld3NJbmZvEgoKAklEGAIgASgFEhUKDVVubG9ja0xl\r\n            dmVsSWQYAyABKAUSDgoGRHJvcElkGAQgASgFEhAKCERpYWxvZ0lkGAUgASgF\r\n            EgwKBElDT04YBiABKAkSEgoKTmFtZVN0cktleRgHIAEoCRIZChFEZXNjcmlw\r\n            dGlvblN0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaAnniversaryNewsInfo), ConfigDataUnrealSeaAnniversaryNewsInfo.Parser, new string[7] { "ID", "UnlockLevelId", "DropId", "DialogId", "ICON", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
