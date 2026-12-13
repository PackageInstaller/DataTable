using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQmF0dGxlU2NlbmVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLrEwoZQ29uZmlnRGF0YUJhdHRsZVNjZW5lSW5mbxIKCgJJ\r\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhAKCFN0cmF0ZWd5GAQgASgF\r\n            EjgKCkJhdHRsZVJ1bGUYBSABKA4yJC5CbGFja0phY2suQ29uZmlnRGF0YS5C\r\n            YXR0bGVSdWxlVHlwZRIaChJUZWFtQWN0aW9uUHJpb3JpdHkYBiABKAUSDwoH\r\n            VHVybk1heBgHIAEoBRIeChZBdHRhY2tGb3JtYXRpb25Db25kSWRzGAggAygF\r\n            Eh4KFkRlZmVuZEZvcm1hdGlvbkNvbmRJZHMYCSADKAUSHQoVQXR0YWNrV2lu\r\n            Q29uZEdyb3VwSWRzGAogAygFEh0KFURlZmVuZFdpbkNvbmRHcm91cElkcxgL\r\n            IAMoBRIfChdBdHRhY2tTdGF0aWNBY3RvclBvb2xJZBgMIAEoBRIfChdEZWZl\r\n            bmRTdGF0aWNBY3RvclBvb2xJZBgNIAEoBRIbChNBdHRhY2tCYXR0ZUFzc2lz\r\n            dElkGA4gASgFEhsKE0RlZmVuZEJhdHRlQXNzaXN0SWQYDyABKAUSHgoWQXR0\r\n            YWNrVGVhbUZvcm1hdGlvbk1pbhgQIAEoBRIeChZBdHRhY2tUZWFtRm9ybWF0\r\n            aW9uTWF4GBEgASgFEh4KFkRlZmVuZFRlYW1Gb3JtYXRpb25NaW4YEiABKAUS\r\n            HgoWRGVmZW5kVGVhbUZvcm1hdGlvbk1heBgTIAEoBRJFChhBdHRhY2tUZWFt\r\n            Rm9ybWF0aW9uR3JpZHMYFCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5D\r\n            b25mQWN0b3JQb3NlEkUKGERlZmVuZFRlYW1Gb3JtYXRpb25HcmlkcxgVIAMo\r\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmZBY3RvclBvc2USHQoVQXR0\r\n            YWNrVGVhbUJhbkNoYXJMaXN0GBYgAygFEh0KFURlZmVuZFRlYW1CYW5DaGFy\r\n            TGlzdBgXIAMoBRJICg9DaGFyQWN0b3JTZXR1cHMYGCADKAsyLy5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5CYXR0bGVTY2VuZUFjdG9yU2V0dXBJbmZvElQKE0Zh\r\n            Y2lsaXRlQWN0b3JTZXR1cHMYGSADKAsyNy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5CYXR0bGVTY2VuZUZhY2lsaXRlQWN0b3JTZXR1cEluZm8SSgoOR3JpZEJ1\r\n            ZmZTZXR1cHMYGiADKAsyMi5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVT\r\n            Y2VuZUdyaWRCdWZmU2V0dXBJbmZvEkQKD1NjZW5lT2JqZWN0TGlzdBgbIAMo\r\n            CzIrLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZVNjZW5lT2JqZWN0SW5m\r\n            bxIUCgxSZWZyZXNoR3JvdXAYHCADKAUSUgoSVHJpZ2dlckFjdG9yU2V0dXBz\r\n            GB0gAygLMjYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlU2NlbmVUcmln\r\n            Z2VyQWN0b3JTZXR1cEluZm8SNAoKVGVhbUFJSW5mbxgeIAMoCzIgLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLlRlYW1BSUluZm8SUQoXQ2hhbmdlVGVhbUlkQnlQ\r\n            b3NpdGlvbnMYHyADKAsyMC5CbGFja0phY2suQ29uZmlnRGF0YS5DaGFuZ2VU\r\n            ZWFtSWRCeVBvc2l0aW9uSW5mbxITCgtCYXR0bGVNYXBJZBggIAEoBRIYChBC\r\n            YXR0bGVNYXBab25lSWRzGCEgASgFEhcKD0RlZmF1bHROcGNMZXZlbBgiIAEo\r\n            BRIYChBCYXR0bGVNYXBSZXNQYXRoGCMgASgJEh8KF0JhdHRsZUV2ZW50VHJp\r\n            Z2dlckluZm9zGCQgAygFEhwKFEJhdHRsZUFjaGlldmVtZW50SWRzGCUgAygF\r\n            EhwKFEJhdHRsZVRyZWFzdXJlQm94SWRzGCYgAygFEhYKDklzTmVlZFN0YXJT\r\n            dGF0GCcgASgIEhMKC1N0YXJUdXJuTWF4GCggASgFEhMKC1N0YXJEZWFkTWF4\r\n            GCkgASgFEhgKEFByZUJhdHRsZVNjZW5lSWQYKiABKAUSGQoRUG9zdEJhdHRs\r\n            ZVNjZW5lSWQYKyABKAUSGgoSU2NlbmVBY3Rpb25Hcm91cElkGCwgASgFEhwK\r\n            FElzQ2FuU2tpcFNjZW5lQWN0aW9uGC0gASgIEhUKDVNraXBNZXNzYWdlSUQY\r\n            LiABKAUSFQoNQ2FtZXJhVmlzaW9ucxgvIAMoBRIdChVDYW1lcmFEZWZhdWx0\r\n            UG9zaXRpb24YMCADKAUSEgoKSXNTa2lwSW5pdBgxIAEoCBIUCgxJc1NraXBC\r\n            YXR0bGUYMiABKAgSGAoQSXNIaWRlQXV0b0JhdHRsZRgzIAEoCBIUCgxTY2Vu\r\n            ZUVjbGlwc2UYNCABKAUSFQoNQXR0YWNrVGVhbUJHTRg1IAEoCRIVCg1EZWZl\r\n            bmRUZWFtQkdNGDYgASgJEhQKDEZvcm1hdGlvbkJHTRg3IAEoCRIOCgZNaW5N\r\n            YXAYOCABKAkSFgoOU2tpcFNldHRsZW1lbnQYOSABKAgSFwoPQ2FuQXV0b0Nv\r\n            bnRpbnVlGDogASgIEhcKD0N1c3RvbUxvYWRpbmdVSRg7IAMoBRIUCgxIYXNQ\r\n            dmVXYXJGb2cYPCABKAgSFwoPUHZlV2FyRm9nQ29uZmlnGD0gAygFEhsKE09u\r\n            bHlGb3J3YXJkQmFja3dhcmQYPiADKAUSGAoQQ3J1c2hpbmdCbG93RmxhZxg/\r\n            IAEoCBIbChNJc09wZW5OcGNTdGF0aXN0aWNzGEAgASgIEhkKEUJhdHRsZVN0\r\n            YXRDb25kSWRzGEEgAygFEhgKEElzT3Blbk5vdmljZUJ1ZmYYQiABKAgSGAoQ\r\n            SXNGYUJhb1NraWxsT3BlbhhDIAEoCBIfChdGYUJhb0VuZXJneVJlY292ZXJD\r\n            b3VudBhEIAEoBRIWCg5Jc0h1YW5TaG91T3BlbhhFIAEoCBJACg5BdXRvQmF0\r\n            dGxlVHlwZRhGIAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUF1\r\n            dG9QbGF5VHlwZRIYChBDb21iYXRTcGVlZExpbWl0GEcgASgFEhoKEkNvbWJh\r\n            dEFuaU1vZGVMaW1pdBhIIAEoBRIMCgRNYXBzGEkgAygFEhgKEFBvc3RQcm9j\r\n            ZXNzSW5kZXgYSiABKAUSFgoOQmlnQmxvb2RCb3NzSWQYSyABKAUSFwoPU2Nl\r\n            bmVOYW1lU3RyS2V5GEwgASgJEhsKE0F0dGFja1dpbkRlc2NTdHJLZXkYTSAB\r\n            KAkSHAoURGVmZW5kTG9zZURlc2NTdHJLZXkYTiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneInfo), ConfigDataBattleSceneInfo.Parser, new string[77]
			{
				"ID", "VersionTag", "Strategy", "BattleRule", "TeamActionPriority", "TurnMax", "AttackFormationCondIds", "DefendFormationCondIds", "AttackWinCondGroupIds", "DefendWinCondGroupIds",
				"AttackStaticActorPoolId", "DefendStaticActorPoolId", "AttackBatteAssistId", "DefendBatteAssistId", "AttackTeamFormationMin", "AttackTeamFormationMax", "DefendTeamFormationMin", "DefendTeamFormationMax", "AttackTeamFormationGrids", "DefendTeamFormationGrids",
				"AttackTeamBanCharList", "DefendTeamBanCharList", "CharActorSetups", "FaciliteActorSetups", "GridBuffSetups", "SceneObjectList", "RefreshGroup", "TriggerActorSetups", "TeamAIInfo", "ChangeTeamIdByPositions",
				"BattleMapId", "BattleMapZoneIds", "DefaultNpcLevel", "BattleMapResPath", "BattleEventTriggerInfos", "BattleAchievementIds", "BattleTreasureBoxIds", "IsNeedStarStat", "StarTurnMax", "StarDeadMax",
				"PreBattleSceneId", "PostBattleSceneId", "SceneActionGroupId", "IsCanSkipSceneAction", "SkipMessageID", "CameraVisions", "CameraDefaultPosition", "IsSkipInit", "IsSkipBattle", "IsHideAutoBattle",
				"SceneEclipse", "AttackTeamBGM", "DefendTeamBGM", "FormationBGM", "MinMap", "SkipSettlement", "CanAutoContinue", "CustomLoadingUI", "HasPveWarFog", "PveWarFogConfig",
				"OnlyForwardBackward", "CrushingBlowFlag", "IsOpenNpcStatistics", "BattleStatCondIds", "IsOpenNoviceBuff", "IsFaBaoSkillOpen", "FaBaoEnergyRecoverCount", "IsHuanShouOpen", "AutoBattleType", "CombatSpeedLimit",
				"CombatAniModeLimit", "Maps", "PostProcessIndex", "BigBloodBossId", "SceneNameStrKey", "AttackWinDescStrKey", "DefendLoseDescStrKey"
			}, null, null, null)
		}));
	}
}
