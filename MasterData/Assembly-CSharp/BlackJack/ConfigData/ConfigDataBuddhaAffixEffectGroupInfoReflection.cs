using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaAffixEffectGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaAffixEffectGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQnVkZGhhQWZmaXhFZmZlY3RHcm91cEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrYCCiRDb25maWdEYXRhQnVkZGhhQWZm\r\n            aXhFZmZlY3RHcm91cEluZm8SCgoCSUQYAiABKAUSEgoKQnVmQmdJbWFnZRgD\r\n            IAEoCRIYChBCdWZTZWxlY3RCZ0ltYWdlGAQgASgJEhQKDERlYnVmQmdJbWFn\r\n            ZRgFIAEoCRIaChJEZWJ1ZlNlbGVjdEJnSW1hZ2UYBiABKAkSGAoQQnVmUHJl\r\n            Zml4QmdJbWFnZRgHIAEoCRIeChZCdWZTdWZmaXhTZWxlY3RCZ0ltYWdlGAgg\r\n            ASgJEhoKEkRlYnVmUHJlZml4QmdJbWFnZRgJIAEoCRIgChhEZWJ1ZlN1ZmZp\r\n            eFNlbGVjdEJnSW1hZ2UYCiABKAkSFQoNSGlkZGVuQmdJbWFnZRgLIAEoCRIT\r\n            CgtIaWRkZW5JbWFnZRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaAffixEffectGroupInfo), ConfigDataBuddhaAffixEffectGroupInfo.Parser, new string[11]
			{
				"ID", "BufBgImage", "BufSelectBgImage", "DebufBgImage", "DebufSelectBgImage", "BufPrefixBgImage", "BufSuffixSelectBgImage", "DebufPrefixBgImage", "DebufSuffixSelectBgImage", "HiddenBgImage",
				"HiddenImage"
			}, null, null, null)
		}));
	}
}
