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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhR0RUcmlidWxhdGlvbkJvc3NCYXR0bGVJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLDBAolQ29uZmlnRGF0YUdEVHJpYnVs\r\n            YXRpb25Cb3NzQmF0dGxlSW5mbxIKCgJJRBgCIAEoBRIWCg5Ob3JtYWxCYXR0\r\n            bGVJRBgDIAEoBRIXCg9Cb3NzSWNvblJlc1BhdGgYBCABKAkSFAoMSGFyZEJh\r\n            dHRsZUlEGAUgASgFEhcKD05vcm1hbFNjb3JlQmFzZRgGIAEoBRIVCg1IYXJk\r\n            U2NvcmVCYXNlGAcgASgFEhsKE05vcm1hbEJhc2VTY29yZVBhcmEYCCABKAUS\r\n            GQoRSGFyZEJhc2VTY29yZVBhcmEYCSABKAUSFQoNUGFyYW1hdGVSb3VuZBgK\r\n            IAEoBRIUCgxQYXJhbWF0ZVR1cm4YCyABKAUSFAoMUGFyYW1hdGVUZWFtGAwg\r\n            ASgFEhUKDVBhcmFtYXRlRGVhdGgYDSABKAUSFgoOUGFyYW1hdGVTUEhlcm8Y\r\n            DiABKAUSFwoPQmF0dGxlUmVjb3JkTnVtGA8gASgFEhgKEERlZm9yZURpYWxv\r\n            Z3VlSWQYECABKAUSFwoPQWZ0ZXJEaWFsb2d1ZUlkGBEgASgFEhEKCUR1bW15\r\n            TmFtZRgSIAEoCRITCgtCb3NzUmVzUGF0aBgTIAEoCRIVCg1DcmljbGVSZXNQ\r\n            YXRoGBQgASgJEjYKDUJvc3NBY3RvclNpZ24YFSABKA4yHy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5BY3RvclNpZ24SEgoKTmFtZVN0cktleRgWIAEoCRIWCg5C\r\n            b3NzTmFtZVN0cktleRgXIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
