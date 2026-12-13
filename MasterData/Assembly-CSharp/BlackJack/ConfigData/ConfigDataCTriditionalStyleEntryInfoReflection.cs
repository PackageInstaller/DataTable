using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFbnRyeUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrsBCiRDb25maWdEYXRhQ1RyaWRpdGlv\r\n            bmFsU3R5bGVFbnRyeUluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJRBgD\r\n            IAEoBRIQCghMZXZlbElkcxgEIAMoBRISCgpNaXNzaW9uSWRzGAUgAygFEhcK\r\n            D0xldmVsVXBCdWZDb3VudBgGIAEoBRIYChBFeHBDaGFyQ291bnRDb2VmGAcg\r\n            AygFEhoKElN1YlRpdGxlTmFtZVN0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleEntryInfo), ConfigDataCTriditionalStyleEntryInfo.Parser, new string[7] { "ID", "ActivityID", "LevelIds", "MissionIds", "LevelUpBufCount", "ExpCharCountCoef", "SubTitleNameStrKey" }, null, null, null)
		}));
	}
}
