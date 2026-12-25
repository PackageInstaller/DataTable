using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUmVmaW5lRGVtb25FbnRyeUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvItQBCh5Db25maWdEYXRhUmVmaW5lRGVtb25FbnRy\r\n            eUluZm8SCgoCSUQYAiABKAUSFAoMTWF0ZXJpYWxMaXN0GAMgAygFEhUKDURp\r\n            c3BhdGNoSW5mb3MYBCADKAUSFQoNQ29uZE9yZGVyTGlzdBgFIAMoBRIXCg9S\r\n            ZWNpcGVGaXJlSW5mb3MYBiADKAUSGAoQR2FtZVRvdGFsU2Vjb25kcxgHIAEo\r\n            BRIUCgxJbmZvTWlzc2lvbnMYCCADKAUSGQoRQ2hhbGxlbmdlTWlzc2lvbnMY\r\n            CSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonEntryInfo), ConfigDataRefineDemonEntryInfo.Parser, new string[8] { "ID", "MaterialList", "DispatchInfos", "CondOrderList", "RecipeFireInfos", "GameTotalSeconds", "InfoMissions", "ChallengeMissions" }, null, null, null)
		}));
	}
}
