using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVGVhcmxlc3NHYXRlSXRlbUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIrcECh5Db25maWdEYXRhVGVhcmxlc3NHYXRlSXRl\r\n            bUluZm8SCgoCSUQYAiABKAUSPAoISXRlbVR5cGUYAyABKA4yKi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVJdGVtVHlwZRItCgRTaWduGAQg\r\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhAKCElzUmVw\r\n            ZWF0GAUgASgIEg8KB0VmZmVjdHMYBiADKAUSDgoGUmV3YXJkGAcgASgFEhEK\r\n            CUlzTXVzdEhpdBgIIAEoCBINCgVFZnhsZBgJIAEoBRIQCghNYXhDb3VudBgK\r\n            IAEoBRI8ChRSZWN5Y2xlRXhjaGFuZ2VJdGVtcxgLIAMoCzIeLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvEhYKDlNob3dFZmZlY3RCdWZzGAwgAygF\r\n            EhIKCklzTXVsdGlwbGUYDSABKAgSFAoMRnVuY3Rpb25pY29uGA4gASgJEhAK\r\n            CFR5cGVpY29uGA8gASgJEkQKElNob3dQcm9wZXJ0aWVzTGlzdBgQIAMoCzIo\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxINCgVT\r\n            Y29yZRgRIAEoBRINCgVTb3VuZBgSIAEoCRISCgpEZXNjU3RyS2V5GBMgASgJ\r\n            EhMKC0ZpZWxkU3RyS2V5GBQgASgJEhYKDkZpZWxkVGlwU3RyS2V5GBUgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateItemInfo), ConfigDataTearlessGateItemInfo.Parser, new string[20]
			{
				"ID", "ItemType", "Sign", "IsRepeat", "Effects", "Reward", "IsMustHit", "Efxld", "MaxCount", "RecycleExchangeItems",
				"ShowEffectBufs", "IsMultiple", "Functionicon", "Typeicon", "ShowPropertiesList", "Score", "Sound", "DescStrKey", "FieldStrKey", "FieldTipStrKey"
			}, null, null, null)
		}));
	}
}
