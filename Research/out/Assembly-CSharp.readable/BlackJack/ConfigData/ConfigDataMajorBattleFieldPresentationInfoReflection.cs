using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldPresentationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldPresentationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFByZXNlbnRhdGlvbkluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrwBCipDb25maWdEYXRhTWFq\r\n            b3JCYXR0bGVGaWVsZFByZXNlbnRhdGlvbkluZm8SCgoCSUQYAiABKAUSGAoQ\r\n            UHJlc2VudGF0aW9uVHlwZRgDIAEoBRIQCghQbGF5TW9kZRgEIAEoBRIKCgJQ\r\n            MRgFIAEoBRIKCgJQMhgGIAEoBRILCgNTUDEYByABKAkSDQoFVm9pY2UYCCAB\r\n            KAkSDgoGU29ydElkGAkgASgFEhIKClRleHRTdHJLZXkYCiABKAliBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldPresentationInfo), ConfigDataMajorBattleFieldPresentationInfo.Parser, new string[9] { "ID", "PresentationType", "PlayMode", "P1", "P2", "SP1", "Voice", "SortId", "TextStrKey" }, null, null, null)
		}));
	}
}
