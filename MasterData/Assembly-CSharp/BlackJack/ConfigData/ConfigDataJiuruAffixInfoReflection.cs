using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhSml1cnVBZmZpeEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIrgCChhDb25maWdEYXRhSml1cnVBZmZpeEluZm8SCgoCSUQY\n            AiABKAUSMgoEVHlwZRgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLkpp\n            dXJ1QWZmaXhUeXBlEj4KCkVmZmVjdFR5cGUYBCABKA4yKi5CbGFja0phY2su\n            Q29uZmlnRGF0YS5KaXVydUFmZml4RWZmZWN0VHlwZRJCCgxFZmZlY3RUYXJn\n            ZXQYBSABKA4yLC5CbGFja0phY2suQ29uZmlnRGF0YS5KaXVydUFmZml4RWZm\n            ZWN0VGFyZ2V0EhEKCVBhcmFtTGlzdBgGIAMoBRIMCgRJY29uGAcgASgJEg8K\n            B1Zpc2libGUYCCABKAgSEgoKTmFtZVN0cktleRgJIAEoCRISCgpEZXNjU3Ry\n            S2V5GAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruAffixInfo), ConfigDataJiuruAffixInfo.Parser, new string[9] { "ID", "Type", "EffectType", "EffectTarget", "ParamList", "Icon", "Visible", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
