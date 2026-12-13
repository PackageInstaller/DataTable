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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVMZXZlbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIt8BCiFDb25maWdEYXRhR3VpbGRCYXR0bGVQ\r\n            dmVMZXZlbEluZm8SCgoCSUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJRBgDIAEo\r\n            BRIVCg1TdWNjZXNzRHJvcElkGAQgASgFEhIKCkZhaWxEcm9wSWQYBSABKAUS\r\n            FAoMU3VjY2Vzc1Njb3JlGAYgASgFEhEKCUZhaWxTY29yZRgHIAEoBRIcChRT\r\n            dWNjZXNzQWRkU3dlZXBDb3VudBgIIAEoBRIRCglTd2VlcENvaW4YCSABKAUS\r\n            EgoKRGVzY1N0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveLevelInfo), ConfigDataGuildBattlePveLevelInfo.Parser, new string[9] { "ID", "BattleSceneID", "SuccessDropId", "FailDropId", "SuccessScore", "FailScore", "SuccessAddSweepCount", "SweepCoin", "DescStrKey" }, null, null, null)
		}));
	}
}
