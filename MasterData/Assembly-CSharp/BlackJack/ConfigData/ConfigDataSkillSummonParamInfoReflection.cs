using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillSummonParamInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillSummonParamInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhU2tpbGxTdW1tb25QYXJhbUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIloKHkNvbmZpZ0RhdGFTa2lsbFN1bW1vblBhcmFt\n            SW5mbxIKCgJJRBgCIAEoBRIOCgZDaGFySWQYAyABKAUSDQoFTGV2ZWwYBCAB\n            KAUSDQoFQ291bnQYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillSummonParamInfo), ConfigDataSkillSummonParamInfo.Parser, new string[4] { "ID", "CharId", "Level", "Count" }, null, null, null)
		}));
	}
}
