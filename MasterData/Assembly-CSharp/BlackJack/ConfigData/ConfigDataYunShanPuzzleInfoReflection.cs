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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhWXVuU2hhblB1enpsZUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvItkBChtDb25maWdEYXRhWXVuU2hhblB1enpsZUluZm8S\n            CgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRIOCgZDaGFySWQYBCAB\n            KAUSEwoLUHJlRGlhbG9nSWQYBSABKAUSFwoPU3VjY2Vzc0RpYWxvZ0lkGAYg\n            ASgFEhQKDEZhaWxEaWFsb2dJZBgHIAEoBRISCgpPcHRpb25MaXN0GAggAygF\n            EhcKD1N1Y2Nlc3NPcHRpb25JZBgJIAEoBRIZChFQdXp6bGVXb3Jkc1N0cktl\n            eRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanPuzzleInfo), ConfigDataYunShanPuzzleInfo.Parser, new string[9] { "ID", "VersionTag", "CharId", "PreDialogId", "SuccessDialogId", "FailDialogId", "OptionList", "SuccessOptionId", "PuzzleWordsStrKey" }, null, null, null)
		}));
	}
}
