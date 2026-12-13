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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQnVkZGhhQWZmaXhFZmZlY3RHcm91cEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrYCCiRDb25maWdEYXRhQnVkZGhhQWZm\n            aXhFZmZlY3RHcm91cEluZm8SCgoCSUQYAiABKAUSEgoKQnVmQmdJbWFnZRgD\n            IAEoCRIYChBCdWZTZWxlY3RCZ0ltYWdlGAQgASgJEhQKDERlYnVmQmdJbWFn\n            ZRgFIAEoCRIaChJEZWJ1ZlNlbGVjdEJnSW1hZ2UYBiABKAkSGAoQQnVmUHJl\n            Zml4QmdJbWFnZRgHIAEoCRIeChZCdWZTdWZmaXhTZWxlY3RCZ0ltYWdlGAgg\n            ASgJEhoKEkRlYnVmUHJlZml4QmdJbWFnZRgJIAEoCRIgChhEZWJ1ZlN1ZmZp\n            eFNlbGVjdEJnSW1hZ2UYCiABKAkSFQoNSGlkZGVuQmdJbWFnZRgLIAEoCRIT\n            CgtIaWRkZW5JbWFnZRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
