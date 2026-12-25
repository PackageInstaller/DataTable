using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleDefFormationIndexInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleDefFormationIndexInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhR3VpbGRCYXR0bGVEZWZGb3JtYXRpb25JbmRleEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrwBCipDb25maWdEYXRhR3Vp\r\n            bGRCYXR0bGVEZWZGb3JtYXRpb25JbmRleEluZm8SCgoCSUQYAiABKAUSEAoI\r\n            RGlzdGFuY2UYAyABKAUSFAoMU3VjY2Vzc1Njb3JlGAQgASgFEhEKCUZhaWxT\r\n            Y29yZRgFIAEoBRIVCg1TdWNjZXNzRHJvcElkGAYgASgFEhIKCkZhaWxEcm9w\r\n            SWQYByABKAUSHAoUU3VjY2Vzc0FkZFN3ZWVwQ291bnQYCCABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleDefFormationIndexInfo), ConfigDataGuildBattleDefFormationIndexInfo.Parser, new string[7] { "ID", "Distance", "SuccessScore", "FailScore", "SuccessDropId", "FailDropId", "SuccessAddSweepCount" }, null, null, null)
		}));
	}
}
