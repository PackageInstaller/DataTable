using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhQ2FtcEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIq0CChJDb25maWdEYXRhQ2FtcEluZm8SCgoCSUQYAiABKAUSLAoEVHlw\r\n            ZRgDIAEoDjIeLkJsYWNrSmFjay5Db25maWdEYXRhLkNhbXBUeXBlEg0KBVNj\r\n            ZW5lGAQgASgJEhAKCE1pbUltYWdlGAUgASgJEhEKCUNhbkNoYW5nZRgGIAEo\r\n            CBIVCg1TdGFydFRpbWVMaW5lGAcgASgFEgsKA0JnbRgIIAEoCRIxCgxXUEJH\r\n            TVNldHRpbmcYCSADKAsyGy5CbGFja0phY2suQ29uZmlnRGF0YS5XUEJHTRIS\r\n            CgpOZWVkVW5sb2NrGAogASgIEhAKCElzSW5Eb29yGAsgASgIEhIKCk5hbWVT\r\n            dHJLZXkYDCABKAkSGAoQVW5sb2NrSW5mb1N0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampInfo), ConfigDataCampInfo.Parser, new string[12]
			{
				"ID", "Type", "Scene", "MimImage", "CanChange", "StartTimeLine", "Bgm", "WPBGMSetting", "NeedUnlock", "IsInDoor",
				"NameStrKey", "UnlockInfoStrKey"
			}, null, null, null)
		}));
	}
}
