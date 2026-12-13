using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaRankingRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaRankingRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhUGVha0FyZW5hUmFua2luZ1Jld2FyZEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIoUBCiRDb25maWdEYXRhUGVha0FyZW5h\r\n            UmFua2luZ1Jld2FyZEluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIM\r\n            CgRSYW5rGAQgASgFEiMKG1JhbmtpbmdSZXdhcmRNYWlsVGVtcGxhdGVJZBgF\r\n            IAEoBRIQCghTZWFzb25JZBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaRankingRewardInfo), ConfigDataPeakArenaRankingRewardInfo.Parser, new string[5] { "ID", "Name", "Rank", "RankingRewardMailTemplateId", "SeasonId" }, null, null, null)
		}));
	}
}
