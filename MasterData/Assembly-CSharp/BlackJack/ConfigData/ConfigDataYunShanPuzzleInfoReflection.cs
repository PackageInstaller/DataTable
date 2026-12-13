using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanPuzzleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanPuzzleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhWXVuU2hhblB1enpsZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvItkBChtDb25maWdEYXRhWXVuU2hhblB1enpsZUluZm8S\r\n            CgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRIOCgZDaGFySWQYBCAB\r\n            KAUSEwoLUHJlRGlhbG9nSWQYBSABKAUSFwoPU3VjY2Vzc0RpYWxvZ0lkGAYg\r\n            ASgFEhQKDEZhaWxEaWFsb2dJZBgHIAEoBRISCgpPcHRpb25MaXN0GAggAygF\r\n            EhcKD1N1Y2Nlc3NPcHRpb25JZBgJIAEoBRIZChFQdXp6bGVXb3Jkc1N0cktl\r\n            eRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanPuzzleInfo), ConfigDataYunShanPuzzleInfo.Parser, new string[9] { "ID", "VersionTag", "CharId", "PreDialogId", "SuccessDialogId", "FailDialogId", "OptionList", "SuccessOptionId", "PuzzleWordsStrKey" }, null, null, null)
		}));
	}
}
