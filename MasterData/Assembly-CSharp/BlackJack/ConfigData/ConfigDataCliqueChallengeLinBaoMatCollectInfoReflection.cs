using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeLinBaoMatCollectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeLinBaoMatCollectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlTGluQmFvTWF0Q29sbGVjdElu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItMBCi1Db25maWdEYXRh\n            Q2xpcXVlQ2hhbGxlbmdlTGluQmFvTWF0Q29sbGVjdEluZm8SCgoCSUQYAiAB\n            KAUSNwoKQ29uZGl0aW9ucxgDIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbmRpdGlvbkluZm8SFgoOU3dlZXBQbGF5ZXJFeHAYBCABKAUSFwoPU3dl\n            ZXBFbmVyZ3lDb3N0GAUgASgFEhkKEUlzQWNjdW11bGF0ZVRpbWVzGAYgASgI\n            EhEKCU1hdERyb3BJZBgHIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeLinBaoMatCollectInfo), ConfigDataCliqueChallengeLinBaoMatCollectInfo.Parser, new string[6] { "ID", "Conditions", "SweepPlayerExp", "SweepEnergyCost", "IsAccumulateTimes", "MatDropId" }, null, null, null)
		}));
	}
}
