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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhQmF0dGxlU2NlbmVJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLrEwoZQ29uZmlnRGF0YUJhdHRsZVNjZW5lSW5mbxIKCgJJ\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhAKCFN0cmF0ZWd5GAQgASgF\n            EjgKCkJhdHRsZVJ1bGUYBSABKA4yJC5CbGFja0phY2suQ29uZmlnRGF0YS5C\n            YXR0bGVSdWxlVHlwZRIaChJUZWFtQWN0aW9uUHJpb3JpdHkYBiABKAUSDwoH\n            VHVybk1heBgHIAEoBRIeChZBdHRhY2tGb3JtYXRpb25Db25kSWRzGAggAygF\n            Eh4KFkRlZmVuZEZvcm1hdGlvbkNvbmRJZHMYCSADKAUSHQoVQXR0YWNrV2lu\n            Q29uZEdyb3VwSWRzGAogAygFEh0KFURlZmVuZFdpbkNvbmRHcm91cElkcxgL\n            IAMoBRIfChdBdHRhY2tTdGF0aWNBY3RvclBvb2xJZBgMIAEoBRIfChdEZWZl\n            bmRTdGF0aWNBY3RvclBvb2xJZBgNIAEoBRIbChNBdHRhY2tCYXR0ZUFzc2lz\n            dElkGA4gASgFEhsKE0RlZmVuZEJhdHRlQXNzaXN0SWQYDyABKAUSHgoWQXR0\n            YWNrVGVhbUZvcm1hdGlvbk1pbhgQIAEoBRIeChZBdHRhY2tUZWFtRm9ybWF0\n            aW9uTWF4GBEgASgFEh4KFkRlZmVuZFRlYW1Gb3JtYXRpb25NaW4YEiABKAUS\n            HgoWRGVmZW5kVGVhbUZvcm1hdGlvbk1heBgTIAEoBRJFChhBdHRhY2tUZWFt\n            Rm9ybWF0aW9uR3JpZHMYFCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5D\n            b25mQWN0b3JQb3NlEkUKGERlZmVuZFRlYW1Gb3JtYXRpb25HcmlkcxgVIAMo\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmZBY3RvclBvc2USHQoVQXR0\n            YWNrVGVhbUJhbkNoYXJMaXN0GBYgAygFEh0KFURlZmVuZFRlYW1CYW5DaGFy\n            TGlzdBgXIAMoBRJICg9DaGFyQWN0b3JTZXR1cHMYGCADKAsyLy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5CYXR0bGVTY2VuZUFjdG9yU2V0dXBJbmZvElQKE0Zh\n            Y2lsaXRlQWN0b3JTZXR1cHMYGSADKAsyNy5CbGFja0phY2suQ29uZmlnRGF0\n            YS5CYXR0bGVTY2VuZUZhY2lsaXRlQWN0b3JTZXR1cEluZm8SSgoOR3JpZEJ1\n            ZmZTZXR1cHMYGiADKAsyMi5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVT\n            Y2VuZUdyaWRCdWZmU2V0dXBJbmZvEkQKD1NjZW5lT2JqZWN0TGlzdBgbIAMo\n            CzIrLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZVNjZW5lT2JqZWN0SW5m\n            bxIUCgxSZWZyZXNoR3JvdXAYHCADKAUSUgoSVHJpZ2dlckFjdG9yU2V0dXBz\n            GB0gAygLMjYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlU2NlbmVUcmln\n            Z2VyQWN0b3JTZXR1cEluZm8SNAoKVGVhbUFJSW5mbxgeIAMoCzIgLkJsYWNr\n            SmFjay5Db25maWdEYXRhLlRlYW1BSUluZm8SUQoXQ2hhbmdlVGVhbUlkQnlQ\n            b3NpdGlvbnMYHyADKAsyMC5CbGFja0phY2suQ29uZmlnRGF0YS5DaGFuZ2VU\n            ZWFtSWRCeVBvc2l0aW9uSW5mbxITCgtCYXR0bGVNYXBJZBggIAEoBRIYChBC\n            YXR0bGVNYXBab25lSWRzGCEgASgFEhcKD0RlZmF1bHROcGNMZXZlbBgiIAEo\n            BRIYChBCYXR0bGVNYXBSZXNQYXRoGCMgASgJEh8KF0JhdHRsZUV2ZW50VHJp\n            Z2dlckluZm9zGCQgAygFEhwKFEJhdHRsZUFjaGlldmVtZW50SWRzGCUgAygF\n            EhwKFEJhdHRsZVRyZWFzdXJlQm94SWRzGCYgAygFEhYKDklzTmVlZFN0YXJT\n            dGF0GCcgASgIEhMKC1N0YXJUdXJuTWF4GCggASgFEhMKC1N0YXJEZWFkTWF4\n            GCkgASgFEhgKEFByZUJhdHRsZVNjZW5lSWQYKiABKAUSGQoRUG9zdEJhdHRs\n            ZVNjZW5lSWQYKyABKAUSGgoSU2NlbmVBY3Rpb25Hcm91cElkGCwgASgFEhwK\n            FElzQ2FuU2tpcFNjZW5lQWN0aW9uGC0gASgIEhUKDVNraXBNZXNzYWdlSUQY\n            LiABKAUSFQoNQ2FtZXJhVmlzaW9ucxgvIAMoBRIdChVDYW1lcmFEZWZhdWx0\n            UG9zaXRpb24YMCADKAUSEgoKSXNTa2lwSW5pdBgxIAEoCBIUCgxJc1NraXBC\n            YXR0bGUYMiABKAgSGAoQSXNIaWRlQXV0b0JhdHRsZRgzIAEoCBIUCgxTY2Vu\n            ZUVjbGlwc2UYNCABKAUSFQoNQXR0YWNrVGVhbUJHTRg1IAEoCRIVCg1EZWZl\n            bmRUZWFtQkdNGDYgASgJEhQKDEZvcm1hdGlvbkJHTRg3IAEoCRIOCgZNaW5N\n            YXAYOCABKAkSFgoOU2tpcFNldHRsZW1lbnQYOSABKAgSFwoPQ2FuQXV0b0Nv\n            bnRpbnVlGDogASgIEhcKD0N1c3RvbUxvYWRpbmdVSRg7IAMoBRIUCgxIYXNQ\n            dmVXYXJGb2cYPCABKAgSFwoPUHZlV2FyRm9nQ29uZmlnGD0gAygFEhsKE09u\n            bHlGb3J3YXJkQmFja3dhcmQYPiADKAUSGAoQQ3J1c2hpbmdCbG93RmxhZxg/\n            IAEoCBIbChNJc09wZW5OcGNTdGF0aXN0aWNzGEAgASgIEhkKEUJhdHRsZVN0\n            YXRDb25kSWRzGEEgAygFEhgKEElzT3Blbk5vdmljZUJ1ZmYYQiABKAgSGAoQ\n            SXNGYUJhb1NraWxsT3BlbhhDIAEoCBIfChdGYUJhb0VuZXJneVJlY292ZXJD\n            b3VudBhEIAEoBRIWCg5Jc0h1YW5TaG91T3BlbhhFIAEoCBJACg5BdXRvQmF0\n            dGxlVHlwZRhGIAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUF1\n            dG9QbGF5VHlwZRIYChBDb21iYXRTcGVlZExpbWl0GEcgASgFEhoKEkNvbWJh\n            dEFuaU1vZGVMaW1pdBhIIAEoBRIMCgRNYXBzGEkgAygFEhgKEFBvc3RQcm9j\n            ZXNzSW5kZXgYSiABKAUSFgoOQmlnQmxvb2RCb3NzSWQYSyABKAUSFwoPU2Nl\n            bmVOYW1lU3RyS2V5GEwgASgJEhsKE0F0dGFja1dpbkRlc2NTdHJLZXkYTSAB\n            KAkSHAoURGVmZW5kTG9zZURlc2NTdHJLZXkYTiABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
