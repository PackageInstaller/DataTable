using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhRmFCYW9MZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIrUDChhDb25maWdEYXRhRmFCYW9MZXZlbEluZm8SCgoCSUQY\n            AiABKAUSDwoHRmFCYW9JZBgDIAEoBRINCgVMZXZlbBgEIAEoBRJACg5Qcm9w\n            ZXJ0aWVzTGlzdBgFIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1v\n            blByb3BlcnR5SW5mbxIRCglTbG90SW5mb3MYBiADKAUSGQoRU2tpbGxQb2lu\n            dEJ5Rm9yZ2UYByABKAUSDwoHU2tpbGxJZBgIIAEoBRISCgpTa2lsbEdyb3Vw\n            GAkgASgFEhUKDUVuY2hhbnRCdWZJZHMYCiADKAUSFAoMRW5jaGFudEdyb3Vw\n            GAsgASgFEhAKCEVmZmVjdElkGAwgASgFEkQKF0ZvcmdlVW5sb2NrQ29uZElu\n            Zm9MaXN0GA0gAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmFCYW9Db25k\n            SW5mbxIcChRFbmVyZ3lSZWNvdmVyUnVsZUlkcxgOIAMoBRIWCg5DYXJyeVNs\n            b3RSYXRpbxgPIAEoBRIdChVFbmNoYW50QnVmRGVzY3NTdHJLZXkYECABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLevelInfo), ConfigDataFaBaoLevelInfo.Parser, new string[15]
			{
				"ID", "FaBaoId", "Level", "PropertiesList", "SlotInfos", "SkillPointByForge", "SkillId", "SkillGroup", "EnchantBufIds", "EnchantGroup",
				"EffectId", "ForgeUnlockCondInfoList", "EnergyRecoverRuleIds", "CarrySlotRatio", "EnchantBufDescsStrKey"
			}, null, null, null)
		}));
	}
}
