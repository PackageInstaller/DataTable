using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpringFestivalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpringFestivalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU3ByaW5nRmVzdGl2YWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLZAwocQ29uZmlnRGF0YVNwcmluZ0Zlc3RpdmFsSW5m\r\n            bxIKCgJJRBgCIAEoBRISCgpVSVRhc2tOYW1lGAMgASgJEhUKDVByYXllclJl\r\n            d2FyZHMYBCABKAUSIwobRGVjb3JhdGVCb3hOZWVkRmVzdGl2ZVZhbHVlGAUg\r\n            ASgFEhMKC0RlY29yYXRlQm94GAYgASgFEhoKElBsYXlMaW9uRGFuY2VDb3Vu\r\n            dBgHIAEoBRIaChJQbGF5TWFrZU1vbmV5Q291bnQYCCABKAUSJwofV29yZHNB\r\n            dXNwaWNpb3VzUmVjZWl2ZVdvcmRMaW1pdBgJIAEoBRIkChxXb3Jkc0F1c3Bp\r\n            Y2lvdXNHaXZlV29yZExpbWl0GAogASgFEigKIFdvcmRzQXVzcGljaW91c0hh\r\n            c1dvcmQ0R2l2ZUxpbWl0GAsgASgFEiYKHldvcmRzQXVzcGljaW91c0NvbmZp\r\n            cm1Xb3JkRHJvcBgMIAEoBRIjChtXb3Jkc0F1c3BpY2lvdXNHaXZlV29yZERy\r\n            b3AYDSABKAUSKgoiV29yZHNBdXNwaWNpb3VzU3lzdGVtR2l2ZVdvcmRDb3Vu\r\n            dBgOIAEoBRIeChZXb3Jkc0F1c3BpY2lvdXNTaG93UGV0GA8gASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpringFestivalInfo), ConfigDataSpringFestivalInfo.Parser, new string[14]
			{
				"ID", "UITaskName", "PrayerRewards", "DecorateBoxNeedFestiveValue", "DecorateBox", "PlayLionDanceCount", "PlayMakeMoneyCount", "WordsAuspiciousReceiveWordLimit", "WordsAuspiciousGiveWordLimit", "WordsAuspiciousHasWord4GiveLimit",
				"WordsAuspiciousConfirmWordDrop", "WordsAuspiciousGiveWordDrop", "WordsAuspiciousSystemGiveWordCount", "WordsAuspiciousShowPet"
			}, null, null, null)
		}));
	}
}
