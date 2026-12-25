using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEVudHJ5SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ikQgKI0NvbmZpZ0RhdGFNYWpvckJhdHRs\r\n            ZUZpZWxkRW50cnlJbmZvEgoKAklEGAIgASgFEh0KFU9wZXJhdGlvbmFsQWN0\r\n            aXZpdHlJZBgDIAEoBRINCgVNYXBJZBgEIAEoBRIWCg5Db21tYW5kZXJDb3Vu\r\n            dBgFIAEoBRIWCg5NaW5EZXB1dHlDb3VudBgGIAEoBRIWCg5NYXhEZXB1dHlD\r\n            b3VudBgHIAEoBRIcChRCYXNlRGFpbHlBY3Rpb25Db3VudBgIIAEoBRIUCgxC\r\n            YXNlTW92ZUNvc3QYCSABKAUSHAoUTWluRGVwbG95RGVwdXR5Q291bnQYCiAB\r\n            KAUSGwoTQWxsb3dlZERpZmZpY3VsdGllcxgLIAMoBRIdChVEaWZmaWN1bHRp\r\n            ZXNGcm9tTGV2ZWwYDCADKAUSGAoQU2luZ2xlU3VwcGx5Q29zdBgNIAEoBRIe\r\n            ChZDb21tYW5kZXJFZmZlY3RHcm91cElkGA4gASgFEiAKGEZlYXR1cmVkQ2hh\r\n            cmFjdGVyR3JvdXBJZBgPIAEoBRIVCg1NYXBHcmlkQ291bnRYGBAgASgFEhUK\r\n            DU1hcEdyaWRDb3VudFkYESABKAUSHAoURnJpZW5kbHlHcmlkTW92ZUNvc3QY\r\n            EiABKAUSGQoRRW5lbXlHcmlkTW92ZUNvc3QYEyABKAUSFQoNSW5pdGlhbFN1\r\n            cHBseRgUIAEoBRJEChJFcXVpcFNlcGFyYXRvclR5cGUYFSABKA4yKC5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5FcXVpcFNlcGFyYXRvclR5cGUSGgoSTWF4VGVh\r\n            bURlcHV0eUNvdW50GBYgASgFEhEKCU1heFN1cHBseRgXIAEoBRIcChRCYXR0\r\n            bGVTdXBwbHlCYXNlQ29zdBgYIAEoBRJIChVCYXR0bGVTdXBwbHlFeHRyYUNv\r\n            c3QYGSADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5TdXBwbHlFeHRyYUNv\r\n            c3RJdGVtEkYKFEJhdHRsZVN1cHBseVR1cm5Db3N0GBogAygLMiguQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuU3VwcGx5VHVybkNvc3RJdGVtEiEKGUJhdHRsZUhw\r\n            SW5oZXJpdE1pblBlcmNlbnQYGyABKAUSIgoaQmF0dGxlRGVmZW5kTnBjQWN0\r\n            b3JJZEJhc2UYHCABKAUSFgoOU3ViVGl0bGVTdHJLZXkYHSABKAkSGAoQQmF0\r\n            dGxlTmFtZVN0cktleRgeIAEoCRIXCg9UZWFtTmFtZUFTdHJLZXkYHyABKAkS\r\n            FwoPVGVhbU5hbWVCU3RyS2V5GCAgASgJEhgKEFRhcmdldFRleHRTdHJLZXkY\r\n            ISABKAkSFgoOQmFja1RleHRTdHJLZXkYIiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldEntryInfo), ConfigDataMajorBattleFieldEntryInfo.Parser, new string[33]
			{
				"ID", "OperationalActivityId", "MapId", "CommanderCount", "MinDeputyCount", "MaxDeputyCount", "BaseDailyActionCount", "BaseMoveCost", "MinDeployDeputyCount", "AllowedDifficulties",
				"DifficultiesFromLevel", "SingleSupplyCost", "CommanderEffectGroupId", "FeaturedCharacterGroupId", "MapGridCountX", "MapGridCountY", "FriendlyGridMoveCost", "EnemyGridMoveCost", "InitialSupply", "EquipSeparatorType",
				"MaxTeamDeputyCount", "MaxSupply", "BattleSupplyBaseCost", "BattleSupplyExtraCost", "BattleSupplyTurnCost", "BattleHpInheritMinPercent", "BattleDefendNpcActorIdBase", "SubTitleStrKey", "BattleNameStrKey", "TeamNameAStrKey",
				"TeamNameBStrKey", "TargetTextStrKey", "BackTextStrKey"
			}, null, null, null)
		}));
	}
}
