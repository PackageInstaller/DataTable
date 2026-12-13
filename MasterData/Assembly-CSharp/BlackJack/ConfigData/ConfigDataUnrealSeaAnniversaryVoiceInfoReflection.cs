using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaAnniversaryVoiceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaAnniversaryVoiceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhVW5yZWFsU2VhQW5uaXZlcnNhcnlWb2ljZUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInQKJ0NvbmZpZ0RhdGFVbnJlYWxT\r\n            ZWFBbm5pdmVyc2FyeVZvaWNlSW5mbxIKCgJJRBgCIAEoBRIWCg5VbmxvY2tB\r\n            Y3Rpb25JZBgDIAEoBRIVCg1QZXJmb3JtYW5jZUlkGAQgASgFEg4KBkNoYXJJ\r\n            ZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaAnniversaryVoiceInfo), ConfigDataUnrealSeaAnniversaryVoiceInfo.Parser, new string[4] { "ID", "UnlockActionId", "PerformanceId", "CharId" }, null, null, null)
		}));
	}
}
