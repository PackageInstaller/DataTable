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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhU291U2hlbkZlbmdZYW9MdUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIs0CCh5Db25maWdEYXRhU291U2hlbkZlbmdZYW9M\n            dUluZm8SCgoCSUQYAiABKAUSIQoZR3VpbGRIYWxsTW9uc3RlclJlZmluZXJJ\n            ZBgDIAEoBRITCgtDaGFyYWN0ZXJJZBgEIAEoBRIXCg9VbmxvY2tJbkdhbGxl\n            cnkYBSADKAUSFQoNVW5sb2NrSGVhZEltZxgGIAMoBRISCgpVbmxvY2tOYW1l\n            GAcgAygFEhkKEVVubG9ja0FwcGVhclBsYWNlGAggAygFEhgKEFVubG9ja0Fw\n            cGVhclRpbWUYCSADKAUSOgoKQXBwZWFyVGltZRgKIAMoDjImLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLlNvdVNoZW5EYXlQZXJpb2QSGQoRQXBwZWFyUGxhY2VT\n            dHJLZXkYCyABKAkSFwoPVW5sb2NrVGlwU3RyS2V5GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
