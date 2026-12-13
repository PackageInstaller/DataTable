using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattlePveLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattlePveLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVMZXZlbEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIt8BCiFDb25maWdEYXRhR3VpbGRCYXR0bGVQ\n            dmVMZXZlbEluZm8SCgoCSUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJRBgDIAEo\n            BRIVCg1TdWNjZXNzRHJvcElkGAQgASgFEhIKCkZhaWxEcm9wSWQYBSABKAUS\n            FAoMU3VjY2Vzc1Njb3JlGAYgASgFEhEKCUZhaWxTY29yZRgHIAEoBRIcChRT\n            dWNjZXNzQWRkU3dlZXBDb3VudBgIIAEoBRIRCglTd2VlcENvaW4YCSABKAUS\n            EgoKRGVzY1N0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveLevelInfo), ConfigDataGuildBattlePveLevelInfo.Parser, new string[9] { "ID", "BattleSceneID", "SuccessDropId", "FailDropId", "SuccessScore", "FailScore", "SuccessAddSweepCount", "SweepCoin", "DescStrKey" }, null, null, null)
		}));
	}
}
