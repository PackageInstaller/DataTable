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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhVGVhcmxlc3NHYXRlSXRlbUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIrcECh5Db25maWdEYXRhVGVhcmxlc3NHYXRlSXRl\n            bUluZm8SCgoCSUQYAiABKAUSPAoISXRlbVR5cGUYAyABKA4yKi5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVJdGVtVHlwZRItCgRTaWduGAQg\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhAKCElzUmVw\n            ZWF0GAUgASgIEg8KB0VmZmVjdHMYBiADKAUSDgoGUmV3YXJkGAcgASgFEhEK\n            CUlzTXVzdEhpdBgIIAEoCBINCgVFZnhsZBgJIAEoBRIQCghNYXhDb3VudBgK\n            IAEoBRI8ChRSZWN5Y2xlRXhjaGFuZ2VJdGVtcxgLIAMoCzIeLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkl0ZW1JbmZvEhYKDlNob3dFZmZlY3RCdWZzGAwgAygF\n            EhIKCklzTXVsdGlwbGUYDSABKAgSFAoMRnVuY3Rpb25pY29uGA4gASgJEhAK\n            CFR5cGVpY29uGA8gASgJEkQKElNob3dQcm9wZXJ0aWVzTGlzdBgQIAMoCzIo\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxINCgVT\n            Y29yZRgRIAEoBRINCgVTb3VuZBgSIAEoCRISCgpEZXNjU3RyS2V5GBMgASgJ\n            EhMKC0ZpZWxkU3RyS2V5GBQgASgJEhYKDkZpZWxkVGlwU3RyS2V5GBUgASgJ\n            YgZwcm90bzM="), new FileDescriptor[2]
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
