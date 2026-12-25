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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhWGl5b3VDb25zdEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIokCChhDb25maWdEYXRhWGl5b3VDb25zdEluZm8SCgoCSUQY\r\n            AiABKAUSFQoNR2FtZVJlY29yZE1heBgDIAEoBRISCgpHb2xkSXRlbUlkGAQg\r\n            ASgFEhYKDlBhY2tDb2luSXRlbUlkGAUgASgFEhIKCkdhbWVDb25mSUQYBiAB\r\n            KAUSGgoSRGVmYXVsdERpZmZpY3VsdElEGAcgASgFEj0KEFZldGVyYW5Db25k\r\n            aXRpb24YCCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25J\r\n            bmZvEhQKDFNlbGVjdENhcmRJZBgJIAEoBRIZChFEZXNjcmlwdGlvblN0cktl\r\n            eRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouConstInfo), ConfigDataXiyouConstInfo.Parser, new string[9] { "ID", "GameRecordMax", "GoldItemId", "PackCoinItemId", "GameConfID", "DefaultDifficultID", "VeteranCondition", "SelectCardId", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
