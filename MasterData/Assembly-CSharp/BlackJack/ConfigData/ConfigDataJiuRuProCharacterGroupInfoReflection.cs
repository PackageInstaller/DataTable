using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProCharacterGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProCharacterGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhSml1UnVQcm9DaGFyYWN0ZXJHcm91cEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIusCCiRDb25maWdEYXRhSml1UnVQcm9D\n            aGFyYWN0ZXJHcm91cEluZm8SCgoCSUQYAiABKAUSTAoSQ2hhcmFjdGVyR3Jv\n            dXBUeXBlGAMgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSml1UnVQcm9D\n            aGFyYWN0ZXJHcm91cFR5cGUSGwoTTm9ybWFsQ2hhcmFjdGVyTGlzdBgEIAMo\n            BRITCgtOb3JtYWxDb3VudBgFIAEoBRIZChFSYXJlQ2hhcmFjdGVyTGlzdBgG\n            IAMoBRIRCglSYXJlQ291bnQYByABKAUSGQoRSGVyb0NoYXJhY3Rlckxpc3QY\n            CCADKAUSEQoJSGVyb0NvdW50GAkgASgFEhUKDUZhY2lsaXRpZUxpc3QYCiAD\n            KAUSFgoORmFjaWxpdGllQ291bnQYCyABKAUSGwoTUmFuZG9tQ2hhcmFjdGVy\n            TGlzdBgMIAMoBRIPCgdBZmZpeElkGA0gASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProCharacterGroupInfo), ConfigDataJiuRuProCharacterGroupInfo.Parser, new string[12]
			{
				"ID", "CharacterGroupType", "NormalCharacterList", "NormalCount", "RareCharacterList", "RareCount", "HeroCharacterList", "HeroCount", "FacilitieList", "FacilitieCount",
				"RandomCharacterList", "AffixId"
			}, null, null, null)
		}));
	}
}
