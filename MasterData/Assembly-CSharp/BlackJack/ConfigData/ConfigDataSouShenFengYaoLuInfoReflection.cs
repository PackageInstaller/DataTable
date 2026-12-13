using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenFengYaoLuInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenFengYaoLuInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291U2hlbkZlbmdZYW9MdUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIs0CCh5Db25maWdEYXRhU291U2hlbkZlbmdZYW9M\r\n            dUluZm8SCgoCSUQYAiABKAUSIQoZR3VpbGRIYWxsTW9uc3RlclJlZmluZXJJ\r\n            ZBgDIAEoBRITCgtDaGFyYWN0ZXJJZBgEIAEoBRIXCg9VbmxvY2tJbkdhbGxl\r\n            cnkYBSADKAUSFQoNVW5sb2NrSGVhZEltZxgGIAMoBRISCgpVbmxvY2tOYW1l\r\n            GAcgAygFEhkKEVVubG9ja0FwcGVhclBsYWNlGAggAygFEhgKEFVubG9ja0Fw\r\n            cGVhclRpbWUYCSADKAUSOgoKQXBwZWFyVGltZRgKIAMoDjImLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlNvdVNoZW5EYXlQZXJpb2QSGQoRQXBwZWFyUGxhY2VT\r\n            dHJLZXkYCyABKAkSFwoPVW5sb2NrVGlwU3RyS2V5GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenFengYaoLuInfo), ConfigDataSouShenFengYaoLuInfo.Parser, new string[11]
			{
				"ID", "GuildHallMonsterRefinerId", "CharacterId", "UnlockInGallery", "UnlockHeadImg", "UnlockName", "UnlockAppearPlace", "UnlockAppearTime", "AppearTime", "AppearPlaceStrKey",
				"UnlockTipStrKey"
			}, null, null, null)
		}));
	}
}
