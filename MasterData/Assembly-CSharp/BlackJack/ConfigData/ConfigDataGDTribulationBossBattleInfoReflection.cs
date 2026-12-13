using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationBossBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationBossBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhR0RUcmlidWxhdGlvbkJvc3NCYXR0bGVJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLDBAolQ29uZmlnRGF0YUdEVHJpYnVs\n            YXRpb25Cb3NzQmF0dGxlSW5mbxIKCgJJRBgCIAEoBRIWCg5Ob3JtYWxCYXR0\n            bGVJRBgDIAEoBRIXCg9Cb3NzSWNvblJlc1BhdGgYBCABKAkSFAoMSGFyZEJh\n            dHRsZUlEGAUgASgFEhcKD05vcm1hbFNjb3JlQmFzZRgGIAEoBRIVCg1IYXJk\n            U2NvcmVCYXNlGAcgASgFEhsKE05vcm1hbEJhc2VTY29yZVBhcmEYCCABKAUS\n            GQoRSGFyZEJhc2VTY29yZVBhcmEYCSABKAUSFQoNUGFyYW1hdGVSb3VuZBgK\n            IAEoBRIUCgxQYXJhbWF0ZVR1cm4YCyABKAUSFAoMUGFyYW1hdGVUZWFtGAwg\n            ASgFEhUKDVBhcmFtYXRlRGVhdGgYDSABKAUSFgoOUGFyYW1hdGVTUEhlcm8Y\n            DiABKAUSFwoPQmF0dGxlUmVjb3JkTnVtGA8gASgFEhgKEERlZm9yZURpYWxv\n            Z3VlSWQYECABKAUSFwoPQWZ0ZXJEaWFsb2d1ZUlkGBEgASgFEhEKCUR1bW15\n            TmFtZRgSIAEoCRITCgtCb3NzUmVzUGF0aBgTIAEoCRIVCg1DcmljbGVSZXNQ\n            YXRoGBQgASgJEjYKDUJvc3NBY3RvclNpZ24YFSABKA4yHy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5BY3RvclNpZ24SEgoKTmFtZVN0cktleRgWIAEoCRIWCg5C\n            b3NzTmFtZVN0cktleRgXIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationBossBattleInfo), ConfigDataGDTribulationBossBattleInfo.Parser, new string[22]
			{
				"ID", "NormalBattleID", "BossIconResPath", "HardBattleID", "NormalScoreBase", "HardScoreBase", "NormalBaseScorePara", "HardBaseScorePara", "ParamateRound", "ParamateTurn",
				"ParamateTeam", "ParamateDeath", "ParamateSPHero", "BattleRecordNum", "DeforeDialogueId", "AfterDialogueId", "DummyName", "BossResPath", "CricleResPath", "BossActorSign",
				"NameStrKey", "BossNameStrKey"
			}, null, null, null)
		}));
	}
}
