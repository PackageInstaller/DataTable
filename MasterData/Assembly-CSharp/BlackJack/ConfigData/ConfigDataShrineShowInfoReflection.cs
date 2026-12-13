using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShrineShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShrineShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhU2hyaW5lU2hvd0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvItUBChhDb25maWdEYXRhU2hyaW5lU2hvd0luZm8SCgoCSUQY\n            AiABKAUSPAoPVW5sb2NrQ29uZGl0aW9uGAMgAygLMiMuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxITCgtDaGFyYWN0ZXJJRBgEIAEoBRI2\n            CglUcmFuc2Zvcm0YBSADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5UcmFu\n            c2Zvcm1JbmZvEg0KBUxheWVyGAYgASgFEhMKC1dvcmRzU3RyS2V5GAcgASgJ\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShrineShowInfo), ConfigDataShrineShowInfo.Parser, new string[6] { "ID", "UnlockCondition", "CharacterID", "Transform", "Layer", "WordsStrKey" }, null, null, null)
		}));
	}
}
