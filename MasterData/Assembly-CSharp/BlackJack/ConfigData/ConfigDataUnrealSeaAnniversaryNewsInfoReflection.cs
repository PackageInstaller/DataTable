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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhVW5yZWFsU2VhQW5uaXZlcnNhcnlOZXdzSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iqgEKJkNvbmZpZ0RhdGFVbnJlYWxT\n            ZWFBbm5pdmVyc2FyeU5ld3NJbmZvEgoKAklEGAIgASgFEhUKDVVubG9ja0xl\n            dmVsSWQYAyABKAUSDgoGRHJvcElkGAQgASgFEhAKCERpYWxvZ0lkGAUgASgF\n            EgwKBElDT04YBiABKAkSEgoKTmFtZVN0cktleRgHIAEoCRIZChFEZXNjcmlw\n            dGlvblN0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaAnniversaryNewsInfo), ConfigDataUnrealSeaAnniversaryNewsInfo.Parser, new string[7] { "ID", "UnlockLevelId", "DropId", "DialogId", "ICON", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
