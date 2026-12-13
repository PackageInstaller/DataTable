using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouConstInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouConstInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhWGl5b3VDb25zdEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIokCChhDb25maWdEYXRhWGl5b3VDb25zdEluZm8SCgoCSUQY\n            AiABKAUSFQoNR2FtZVJlY29yZE1heBgDIAEoBRISCgpHb2xkSXRlbUlkGAQg\n            ASgFEhYKDlBhY2tDb2luSXRlbUlkGAUgASgFEhIKCkdhbWVDb25mSUQYBiAB\n            KAUSGgoSRGVmYXVsdERpZmZpY3VsdElEGAcgASgFEj0KEFZldGVyYW5Db25k\n            aXRpb24YCCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25J\n            bmZvEhQKDFNlbGVjdENhcmRJZBgJIAEoBRIZChFEZXNjcmlwdGlvblN0cktl\n            eRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouConstInfo), ConfigDataXiyouConstInfo.Parser, new string[9] { "ID", "GameRecordMax", "GoldItemId", "PackCoinItemId", "GameConfID", "DefaultDifficultID", "VeteranCondition", "SelectCardId", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
