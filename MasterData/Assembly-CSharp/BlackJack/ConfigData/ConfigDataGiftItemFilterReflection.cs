using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGiftItemFilterReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGiftItemFilterReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhR2lmdEl0ZW1GaWx0ZXIucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIoUBChhDb25maWdEYXRhR2lmdEl0ZW1GaWx0ZXISCgoCSUQY\n            AiABKAUSNQoLRmlsdGVySXRlbXMYAyADKAsyIC5CbGFja0phY2suQ29uZmln\n            RGF0YS5GaWx0ZXJJdGVtEhIKCkZpbHRlckljb24YBCABKAkSEgoKRGVzY1N0\n            cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGiftItemFilter), ConfigDataGiftItemFilter.Parser, new string[4] { "ID", "FilterItems", "FilterIcon", "DescStrKey" }, null, null, null)
		}));
	}
}
