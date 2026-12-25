using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVFbnRyeUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIv4CCiFDb25maWdEYXRhU2ltdWxhdGlvbkdh\r\n            bWVFbnRyeUluZm8SCgoCSUQYAiABKAUSDwoHTWF4RGF5cxgDIAEoBRITCgtG\r\n            YW1lR3JvdXBJZBgEIAEoBRITCgtIYWxsVGVjaElkcxgFIAMoBRIUCgxUdW5l\r\n            VGl0bGVJZHMYBiADKAUSEAoIQWN0b3JJZHMYByADKAUSOQoLUmVjdXJpdEZl\r\n            ZXMYCCADKAsyJC5CbGFja0phY2suQ29uZmlnRGF0YS5SZWN1cml0RmVlSW5m\r\n            bxISCgpDb21tZW50SWRzGAkgAygFEhMKC0dpZnRIZWFkSWRzGAogAygFEg8K\r\n            B1Rhc2tJZHMYCyADKAUSOgoOVW5sb2NrQnVpbGRpbmcYDCADKAsyIi5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5TR1VuTG9ja0NvbmQSOQoNVW5sb2NrQ29tbWVu\r\n            dBgNIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLlNHVW5Mb2NrQ29uZGIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameEntryInfo), ConfigDataSimulationGameEntryInfo.Parser, new string[12]
			{
				"ID", "MaxDays", "FameGroupId", "HallTechIds", "TuneTitleIds", "ActorIds", "RecuritFees", "CommentIds", "GiftHeadIds", "TaskIds",
				"UnlockBuilding", "UnlockComment"
			}, null, null, null)
		}));
	}
}
