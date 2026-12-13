using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuhunMaterialReplaceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuhunMaterialReplaceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhU291bFN1aHVuTWF0ZXJpYWxSZXBsYWNlSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8idQomQ29uZmlnRGF0YVNvdWxTdWh1\n            bk1hdGVyaWFsUmVwbGFjZUluZm8SCgoCSUQYAiABKAUSFgoOVGVtcGxhdGVJ\n            ZExpc3QYAyADKAUSFQoNUmVwbGFjZUl0ZW1JZBgEIAEoBRIQCghQcmlvcml0\n            eRgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuhunMaterialReplaceInfo), ConfigDataSoulSuhunMaterialReplaceInfo.Parser, new string[4] { "ID", "TemplateIdList", "ReplaceItemId", "Priority" }, null, null, null)
		}));
	}
}
