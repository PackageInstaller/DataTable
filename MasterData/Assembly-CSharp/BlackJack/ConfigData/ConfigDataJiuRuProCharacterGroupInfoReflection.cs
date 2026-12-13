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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSml1UnVQcm9DaGFyYWN0ZXJHcm91cEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIusCCiRDb25maWdEYXRhSml1UnVQcm9D\r\n            aGFyYWN0ZXJHcm91cEluZm8SCgoCSUQYAiABKAUSTAoSQ2hhcmFjdGVyR3Jv\r\n            dXBUeXBlGAMgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSml1UnVQcm9D\r\n            aGFyYWN0ZXJHcm91cFR5cGUSGwoTTm9ybWFsQ2hhcmFjdGVyTGlzdBgEIAMo\r\n            BRITCgtOb3JtYWxDb3VudBgFIAEoBRIZChFSYXJlQ2hhcmFjdGVyTGlzdBgG\r\n            IAMoBRIRCglSYXJlQ291bnQYByABKAUSGQoRSGVyb0NoYXJhY3Rlckxpc3QY\r\n            CCADKAUSEQoJSGVyb0NvdW50GAkgASgFEhUKDUZhY2lsaXRpZUxpc3QYCiAD\r\n            KAUSFgoORmFjaWxpdGllQ291bnQYCyABKAUSGwoTUmFuZG9tQ2hhcmFjdGVy\r\n            TGlzdBgMIAMoBRIPCgdBZmZpeElkGA0gASgFYgZwcm90bzM="), new FileDescriptor[2]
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
