using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaDialogSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaDialogSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVW5yZWFsU2VhRGlhbG9nU2VjdGlvbkluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIs0BCiRDb25maWdEYXRhVW5yZWFsU2Vh\r\n            RGlhbG9nU2VjdGlvbkluZm8SCgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgD\r\n            IAEoBRIQCghEaWFsb2dJZBgEIAEoBRIXCg9QbGF5ZXJFeHBSZXdhcmQYBSAB\r\n            KAUSFAoMUmV3YXJkRHJvcElkGAYgASgFEhoKEkNvbW1vblJld2FyZERyb3BJ\r\n            ZBgHIAEoBRIUCgxDdXRJblZpZGVvSWQYCCABKAUSEgoKTmFtZVN0cktleRgJ\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaDialogSectionInfo), ConfigDataUnrealSeaDialogSectionInfo.Parser, new string[8] { "ID", "VersionTag", "DialogId", "PlayerExpReward", "RewardDropId", "CommonRewardDropId", "CutInVideoId", "NameStrKey" }, null, null, null)
		}));
	}
}
