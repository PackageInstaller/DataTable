using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterLifeDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterLifeDataReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyTGlmZURhdGEucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIs0BChtDb25maWdEYXRhQ2hhcmFjdGVyTGlmZURhdGES\r\n            CgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEhIKClZlcnNpb25UYWcYBCAB\r\n            KAUSOAoLVW5sb2NrVmFsdWUYBSADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5Db25kaXRpb25JbmZvEhgKEFNtYWxsVGl0bGVTdHJLZXkYBiABKAkSEwoL\r\n            VGl0bGVTdHJLZXkYByABKAkSFQoNQ29udGVudFN0cktleRgIIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterLifeData), ConfigDataCharacterLifeData.Parser, new string[7] { "ID", "CharId", "VersionTag", "UnlockValue", "SmallTitleStrKey", "TitleStrKey", "ContentStrKey" }, null, null, null)
		}));
	}
}
