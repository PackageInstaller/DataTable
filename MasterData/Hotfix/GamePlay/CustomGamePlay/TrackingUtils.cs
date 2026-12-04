#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class TrackingUtils
{
	public enum eTrackingPropertyType
	{
		SceneId,
		ModeId,
		PlayerConfig
	}

	private struct MonsterAliveRecordData
	{
		public float TotalTime;

		public int Count;
	}

	private const string CurrentLevelBaseData = "{0}_{1}_{2}_{3}_{4}";

	private const string RoleBaseData = "{0}_{1}_{2}_{3}_{4}_{5}";

	private const string BDTeamLevelData = "{0}:{1}-{2}";

	private const string RoleCurrentHp = "{0}-{1}";

	private const string EventPosition = "{0},{1},{2}";

	private static readonly eTrackingEventType[] BOT_TRACK_EVENT_TYPE = new eTrackingEventType[4]
	{
		eTrackingEventType.bh_pvp_finish,
		eTrackingEventType.bh_pvp_openchest,
		eTrackingEventType.bh_pvp_shopbuy,
		eTrackingEventType.bh_pvp_shoprefresh
	};

	private const string ServerTime = "server_time";

	private const string UserID = "user_id";

	private const string Extra1 = "extra_1";

	private const string Extra2 = "extra_2";

	private const string Extra3 = "extra_3";

	private const string Extra4 = "extra_4";

	private const string Extra5 = "extra_5";

	private const string Extra6 = "extra_6";

	private const string Extra7 = "extra_7";

	private const string Extra8 = "extra_8";

	private const string Extra9 = "extra_9";

	private const string Extra10 = "extra_10";

	private const string Extra11 = "extra_11";

	private const string Extra12 = "extra_12";

	private const string Extra13 = "extra_13";

	private const string Extra14 = "extra_14";

	private const string Extra15 = "extra_15";

	private const string Extra16 = "extra_16";

	private const string Extra17 = "extra_17";

	private const string Extra18 = "extra_18";

	private const string Extra19 = "extra_19";

	private const string Extra20 = "extra_20";

	private const string Extra21 = "extra_21";

	private const string Extra22 = "extra_22";

	private const string Extra23 = "extra_23";

	private const string Extra24 = "extra_24";

	private const string Extra25 = "extra_25";

	private const string Extra26 = "extra_26";

	private const string Extra27 = "extra_27";

	private const string Extra28 = "extra_28";

	private const string Extra29 = "extra_29";

	private const string Extra30 = "extra_30";

	private const string Extra31 = "extra_31";

	private const string Extra32 = "extra_32";

	private const string Extra33 = "extra_33";

	private const string Extra34 = "extra_34";

	private const string Extra35 = "extra_35";

	private const string Extra36 = "extra_36";

	private const string Extra37 = "extra_37";

	private const string Extra38 = "extra_38";

	private const string Extra39 = "extra_39";

	private const string Extra40 = "extra_40";

	private const string Extra41 = "extra_41";

	private const string Extra42 = "extra_42";

	private const string Extra43 = "extra_43";

	private const string Extra44 = "extra_44";

	private const string Extra45 = "extra_45";

	private const string Extra46 = "extra_46";

	private const string Extra47 = "extra_47";

	private const string Extra48 = "extra_48";

	private const string Extra49 = "extra_49";

	private const string Extra50 = "extra_50";

	private const string Extra51 = "extra_51";

	private const string Extra52 = "extra_52";

	private const string Extra53 = "extra_53";

	private const string Extra54 = "extra_54";

	private const string Extra55 = "extra_55";

	private const string Extra56 = "extra_56";

	private const string Extra57 = "extra_57";

	private const string Extra58 = "extra_58";

	private const string Extra59 = "extra_59";

	private const string Extra60 = "extra_60";

	private const string Extra61 = "extra_61";

	private const string Extra62 = "extra_62";

	private const string Extra63 = "extra_63";

	private const string Extra64 = "extra_64";

	private const string Extra65 = "extra_65";

	private const string Extra66 = "extra_66";

	private const string Extra67 = "extra_67";

	private const string Extra68 = "extra_68";

	private const string Extra69 = "extra_69";

	private const string Extra70 = "extra_70";

	private const string Extra71 = "extra_71";

	private const string Extra72 = "extra_72";

	private const string Extra73 = "extra_73";

	private const string Extra74 = "extra_74";

	private const string Extra75 = "extra_75";

	private const string Extra76 = "extra_76";

	private const string Extra77 = "extra_77";

	private const string Extra78 = "extra_78";

	private const string Extra79 = "extra_79";

	private const string Extra80 = "extra_80";

	private const string Extra81 = "extra_81";

	private const string Extra82 = "extra_82";

	private const string Extra83 = "extra_83";

	private const string Extra84 = "extra_84";

	private const string Extra85 = "extra_85";

	private const string Extra86 = "extra_86";

	private const string Extra87 = "extra_87";

	private const string Extra88 = "extra_88";

	private const string Extra89 = "extra_89";

	private const string Extra90 = "extra_90";

	private const string Extra91 = "extra_91";

	private const string Extra92 = "extra_92";

	private const string Extra93 = "extra_93";

	private const string Extra94 = "extra_94";

	private const string Extra95 = "extra_95";

	private const string Extra96 = "extra_96";

	private const string Extra97 = "extra_97";

	private const string Extra98 = "extra_98";

	private const string Extra99 = "extra_99";

	private const string Extra100 = "extra_100";

	private const string Extra101 = "extra_101";

	private const string Extra102 = "extra_102";

	private const string Extra103 = "extra_103";

	private const string Extra104 = "extra_104";

	private const string Extra105 = "extra_105";

	private const string Extra106 = "extra_106";

	private const string Extra107 = "extra_107";

	private const string Extra108 = "extra_108";

	private const string Extra109 = "extra_109";

	private const string Extra110 = "extra_110";

	private const string Extra111 = "extra_111";

	private const string Extra112 = "extra_112";

	private const string Extra113 = "extra_113";

	private const string Extra114 = "extra_114";

	private const string Extra115 = "extra_115";

	private const string Extra116 = "extra_116";

	private const string Extra117 = "extra_117";

	private const string Extra118 = "extra_118";

	private const string Extra119 = "extra_119";

	private const string Extra120 = "extra_120";

	private const string Extra121 = "extra_121";

	private const string Extra122 = "extra_122";

	private const string Extra123 = "extra_123";

	private const string Extra124 = "extra_124";

	private const string Extra125 = "extra_125";

	private const string Extra126 = "extra_126";

	private const string Extra127 = "extra_127";

	private const string Extra128 = "extra_128";

	private const string Extra129 = "extra_129";

	private const string Extra130 = "extra_130";

	private const string Extra131 = "extra_131";

	private const string Extra132 = "extra_132";

	private const string Extra133 = "extra_133";

	private const string Extra134 = "extra_134";

	private const string Extra135 = "extra_135";

	private const string Extra136 = "extra_136";

	private const string Extra137 = "extra_137";

	private const string Extra138 = "extra_138";

	private const string Extra139 = "extra_139";

	private const string Extra140 = "extra_140";

	private const string Extra141 = "extra_141";

	private const string Extra142 = "extra_142";

	private const string Extra143 = "extra_143";

	private const string Extra144 = "extra_144";

	private const string Extra145 = "extra_145";

	private const string Extra146 = "extra_146";

	private const string Extra147 = "extra_147";

	private const string Extra148 = "extra_148";

	private const string Extra149 = "extra_149";

	private const string Extra150 = "extra_150";

	private const string Occupy1To1LinkData = "{0}:{1}";

	private const string Occupy1To2LinkData = "{0}:{1}-{2}";

	private const string Occupy1To3LinkData = "{0}:{1}-{2}-{3}";

	private const string Occupy1To4LinkData = "{0}:{1}-{2}-{3}-{4}";

	private const string Occupy2LinkData = "{0}-{1}";

	private const string Occupy3LinkData = "{0}-{1}-{2}";

	private const string Occupy4LinkData = "{0}-{1}-{2}-{3}";

	private const string Payload8LinkData = "{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}";

	private const string PayloadFormatStr1 = "{0}:{1}";

	private const string PayloadFormatStr2 = "{0}:{1}-{2}";

	private const string PayloadFormatStr3 = "{0}:{1}-{2}-{3}";

	private const string PayloadFormatStr3UnderLine = "{0}:{1}_{2}_{3}";

	private const string PayloadFormatStr4 = "{0}:{1}-{2}-{3}-{4}";

	public static bool AddTrakingEvent_Bot(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, out TrackingData data)
	{
		return AddTrackingEvent(world, eventType, gameStaticsDetailComp, playerEntity, null, 0, 0, 0, IsTrackBot: true, out data);
	}

	private static string GetCurrentLevelBaseData(World world)
	{
		PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>();
		TowerPOIIDMS? curPveTowerPoiData = LevelUtils.GetCurPveTowerPoiData(world);
		GameFaceDataComponent singletonComponent2 = world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		return $"{singletonComponent2?.Net_PVETowerFloorID ?? 0}_{LevelUtils.GetMapGroupId(world)}_{singletonComponent.CurrentDifficultLevel}_{curPveTowerPoiData?.IDMS ?? 0}_{LevelUtils.GetExtendId(world)}";
	}

	private static int GetRoomStageCount(World world)
	{
		return world.GetSingletonComponent<PVEGameFaceDataComponent>().CurTower2POIIndex + 1;
	}

	private static string GetCurrentPlayerRoleBaseData(World world, PlayerPermanentStaticsDetail PlayerPermanentStaticsDetail)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = PlayerPermanentStaticsDetail.TrackRoleBaseData.Count;
		foreach (TrackRoleBaseData trackRoleBaseDatum in PlayerPermanentStaticsDetail.TrackRoleBaseData)
		{
			stringBuilder.Append($"{trackRoleBaseDatum.RoleId}_{trackRoleBaseDatum.Level}_{trackRoleBaseDatum.RoleSkinID}_{trackRoleBaseDatum.WeaponSkin}_{trackRoleBaseDatum.DecorationId}_{trackRoleBaseDatum.TrailingEffectId}");
			num--;
			if (num != 0)
			{
				stringBuilder.Append(",");
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetCurrentRoleBaseData(World world, Entity? playerEntity, PlayerPermanentStaticsDetail PlayerPermanentStaticsDetail)
	{
		if (playerEntity == null)
		{
			return "";
		}
		if (PlayerPermanentStaticsDetail.CurrentRoleId == 0)
		{
			if (PlayerPermanentStaticsDetail.TrackRoleBaseData.Count > 0)
			{
				TrackRoleBaseData trackRoleBaseData = PlayerPermanentStaticsDetail.TrackRoleBaseData[0];
				return $"{trackRoleBaseData.RoleId}_{trackRoleBaseData.Level}_{trackRoleBaseData.RoleSkinID}_{trackRoleBaseData.WeaponSkin}_{trackRoleBaseData.DecorationId}_{trackRoleBaseData.TrailingEffectId}";
			}
			return "";
		}
		foreach (TrackRoleBaseData trackRoleBaseDatum in PlayerPermanentStaticsDetail.TrackRoleBaseData)
		{
			if (trackRoleBaseDatum.RoleId == PlayerPermanentStaticsDetail.CurrentRoleId)
			{
				return $"{trackRoleBaseDatum.RoleId}_{trackRoleBaseDatum.Level}_{trackRoleBaseDatum.RoleSkinID}_{trackRoleBaseDatum.WeaponSkin}_{trackRoleBaseDatum.DecorationId}_{trackRoleBaseDatum.TrailingEffectId}";
			}
		}
		return "";
	}

	private static string GetBDTeamLevelData(World world, PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		uint teamId = playerPermanentStaticsDetail.TeamId;
		(int, int, int) teamBDLevelInfo = world.GetSingletonComponent<TeamScoreDispatchComponent>().GetTeamBDLevelInfo(world, (int)(teamId - 1));
		return $"{teamBDLevelInfo.Item1}:{teamBDLevelInfo.Item2}-{teamBDLevelInfo.Item3}";
	}

	private static string GetTeamLevelInfoByGroup(World world, uint groupId)
	{
		ModeLevelExpInterface iConfigData = GameConfigManager.GetIConfigData<ModeLevelExpInterface>(world);
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		int gameMode = (int)singletonComponent.GameMode;
		int num = (int)(groupId - 1);
		if (singletonComponent.TeamLevelList.Count > num)
		{
			int exp = singletonComponent.TeamPointsList.get_Item((int)(groupId - 1));
			(int, int, int) curLevelInfo = iConfigData.GetCurLevelInfo(gameMode, exp);
			return $"{curLevelInfo.Item1}:{curLevelInfo.Item2}-{curLevelInfo.Item3}";
		}
		return string.Empty;
	}

	private static string GetTeamLevelInfo(World world, int exp)
	{
		ModeLevelExpInterface iConfigData = GameConfigManager.GetIConfigData<ModeLevelExpInterface>(world);
		int gameMode = (int)world.GetSingletonComponent<GameStateComponent>().GameMode;
		(int, int, int) curLevelInfo = iConfigData.GetCurLevelInfo(gameMode, exp);
		return $"{curLevelInfo.Item1}:{curLevelInfo.Item2}-{curLevelInfo.Item3}";
	}

	private static List<int> GetRoleBDGrooveData(Entity playerEntity)
	{
		List<int> result = new List<int>();
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null || component.RoleBDGrooveList == null)
		{
			return result;
		}
		return component.RoleBDGrooveList.ToList();
	}

	private static List<int> GetRoleBDGrooveData(World world, uint playerEntityId, PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		List<int> result = new List<int>();
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerBDDataComponent component = entity.GetComponent<PlayerBDDataComponent, Game>();
			if (component != null)
			{
				return component.RoleBDGrooveList.ToList();
			}
			return result;
		}
		return playerPermanentStaticsDetail.SpecialBDList;
	}

	private static List<int> GetRoleNormalBDData(Entity playerEntity)
	{
		List<int> result = new List<int>();
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component != null)
		{
			return component.BDGrooveList.ToList();
		}
		return result;
	}

	private static Dictionary<int, int> GetRoleBuffData(World world, PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		return playerPermanentStaticsDetail.BuffDic;
	}

	private static Dictionary<int, int> GetBagData(World world, PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		return playerPermanentStaticsDetail.ItemDic;
	}

	private static List<int> GetRoleNormalBDData(World world, uint playerEntityId, PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		List<int> result = new List<int>();
		Entity entity = world.GetEntity(playerEntityId);
		if (entity != null)
		{
			PlayerBDDataComponent component = entity.GetComponent<PlayerBDDataComponent, Game>();
			if (component != null)
			{
				return component.BDGrooveList.ToList();
			}
			return result;
		}
		return playerPermanentStaticsDetail.BDList;
	}

	private static string GetCurrentHpData(World world, Entity playerEntity)
	{
		PlayerCurrentRoleComponent component = playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, component.CurrentRoleEntityId, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, component.CurrentRoleEntityId, EPropertyEnum.MaxHealth);
		return $"{finalPropertyValue}-{finalPropertyValue2}";
	}

	private static string GetCurrentHpData(PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		float finalHealth = playerPermanentStaticsDetail.FinalHealth;
		float finalMaxHealth = playerPermanentStaticsDetail.FinalMaxHealth;
		return $"{finalHealth}-{finalMaxHealth}";
	}

	private static float GetPlayerJoinTimeTilNow(World world, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		return ((float)world.CommandFrame - playerStaticsDetail.JoinFrame) * world.CurrentFrameCommandFrameInterval;
	}

	private static float GetRoundTimeNow(World world, GameStaticsDetailComponent gameStaticsDetailComponent)
	{
		if (gameStaticsDetailComponent.RoundStartFrame == 0)
		{
			return 0f;
		}
		return (float)(world.CommandFrame - gameStaticsDetailComponent.RoundStartFrame) * world.CurrentFrameCommandFrameInterval;
	}

	private static int GetCurrentRound(World world)
	{
		return world.GetSingletonComponent<GameStateComponent>()?.CurrentRound ?? 0;
	}

	private static string GetKillerMonsterOrRoleReceiveDamageHistory(World world, GameStaticsDetailComponent gameStaticsDetailComp, uint CasualtyPlayerEntityID, int monsterId = -1)
	{
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = gameStaticsDetailComp.TryGetPlayerPermanentStaticsDetail(CasualtyPlayerEntityID);
		float num = 0f;
		foreach (uint roleEntityId in playerPermanentStaticsDetail.RoleEntityIds)
		{
			AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(roleEntityId);
			if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
			{
				continue;
			}
			if (monsterId < 0 && aliveCounters.Count > 0)
			{
				monsterId = (int)aliveCounters[aliveCounters.Count - 1].AttackRoleMonsterID;
			}
			if (monsterId == 0)
			{
				continue;
			}
			foreach (AliveCounter item in aliveCounters)
			{
				if (item.AttackRoleMonsterID == monsterId && !((float)(world.CommandFrame - item.CommandFrame) * world.ConstantCommandFrameInterval > 10f))
				{
					num += item.Counter;
				}
			}
		}
		return $"{monsterId}-{(int)math.ceil(num)}";
	}

	private static string GetAllMonsterRoleReceiveDamageHistory(World world, GameStaticsDetailComponent gameStaticsDetailComp, uint CasualtyPlayerEntityID)
	{
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = gameStaticsDetailComp.TryGetPlayerPermanentStaticsDetail(CasualtyPlayerEntityID);
		float num = 0f;
		Dictionary<uint, float> dictionary = new Dictionary<uint, float>();
		foreach (uint roleEntityId in playerPermanentStaticsDetail.RoleEntityIds)
		{
			AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(roleEntityId);
			if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
			{
				continue;
			}
			foreach (AliveCounter item in aliveCounters)
			{
				if (!((float)(world.CommandFrame - item.CommandFrame) * world.ConstantCommandFrameInterval > 10f))
				{
					if (!dictionary.ContainsKey(item.AttackRoleMonsterID))
					{
						dictionary.Add(item.AttackRoleMonsterID, 0f);
					}
					dictionary[item.AttackRoleMonsterID] += item.Counter;
					num += item.Counter;
				}
			}
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<uint, float> item2 in dictionary)
		{
			list.Add(new string($"{item2.Key}-{(int)math.ceil(item2.Value)}-{item2.Value / num * 100f}%"));
		}
		return string.Join(",", list);
	}

	private static string GetEventPosition(World world, Entity playerEntity)
	{
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntity);
		if (playerControlRole != null)
		{
			return GetEventPosition(playerControlRole);
		}
		return string.Empty;
	}

	private static string GetMonsterPosition(World world, Entity monsterEntity)
	{
		float3 logicPosition = monsterEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		return $"{logicPosition.x},{logicPosition.z},{logicPosition.y}";
	}

	private static string GetEventPosition(Entity roleEntity)
	{
		float3 logicPosition = roleEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		return $"{logicPosition.x},{logicPosition.z},{logicPosition.y}";
	}

	private static string GetEventPosition(PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		float3 finalPos = playerPermanentStaticsDetail.FinalPos;
		return $"{finalPos.x},{finalPos.z},{finalPos.y}";
	}

	private static int GetPlayerOutTime(PlayerPermanentStaticsDetail playerPermanentStaticsDetail)
	{
		return playerPermanentStaticsDetail.PlayerQuitCount;
	}

	private static int GetPlayerQuantityOfAmmunitionConsumed(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[45];
		}
		return num;
	}

	private static int GetPlayerSettlementTypeExistType(World world, uint playerId, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		EGameResultPendState curActionState = world.GetSingletonComponent<GameFaceDataComponent>().CurActionState;
		if (world.GetEntity(playerId) != null && curActionState == EGameResultPendState.Win)
		{
			return 0;
		}
		if (playerStaticsDetail.PlayerQuit == 1)
		{
			return 1;
		}
		return 2;
	}

	private static int GetPlayerAllDieCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[2];
		}
		return num;
	}

	private static int GetPlayerKillMonsterCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[10];
		}
		return num;
	}

	private static string GetPlayerKillMonsterCountWithType(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[10];
			num2 += roleStatisDetail.StatisList[11];
			num3 += roleStatisDetail.StatisList[12];
			num4 += roleStatisDetail.StatisList[13];
		}
		return $"{num}-{num2}-{num3}-{num4}";
	}

	private static string GetBDDamage(World world, uint playerEntityID, GameStaticsDetailComponent gameStaticsDetailComponent)
	{
		PlayerStatisDetail playerStatisDetail = gameStaticsDetailComponent?.TryGetPlayerStatisDetail(playerEntityID);
		if (playerStatisDetail.BdDamageRaiseCollection != null && playerStatisDetail.BdDamageRaiseCollection.BdDamageRaiseInfos != null)
		{
			uint roundStartFrame = gameStaticsDetailComponent.RoundStartFrame;
			List<BDDamageRaiseInfo> bdDamageRaiseInfos = playerStatisDetail.BdDamageRaiseCollection.BdDamageRaiseInfos;
			List<string> list = new List<string>();
			for (int i = 0; i < bdDamageRaiseInfos.Count; i++)
			{
				int num = (int)((float)GetLiveFrame(world, bdDamageRaiseInfos[i].changeFrame, roundStartFrame) * world.ConstantCommandFrameInterval);
				uint num2 = bdDamageRaiseInfos[i].InitFrame;
				if (num2 < roundStartFrame)
				{
					num2 = roundStartFrame;
				}
				num2 -= roundStartFrame;
				uint num3 = (uint)((float)num2 * world.ConstantCommandFrameInterval);
				string item = $"{num3}_{bdDamageRaiseInfos[i].BDSourceId}_{num}_{(int)bdDamageRaiseInfos[i].BDExistTotalDamage}_{(int)bdDamageRaiseInfos[i].BDRaiseDamage}_{bdDamageRaiseInfos[i].BDExistKillCount}";
				list.Add(item);
			}
			return string.Join(",", list);
		}
		return null;
	}

	private static uint GetLiveFrame(World world, List<uint> frame, uint roundStartFame)
	{
		uint num = 0u;
		bool flag = false;
		uint num2 = 0u;
		for (int i = 0; i < frame.Count; i++)
		{
			uint num3 = frame[i];
			if (num3 < roundStartFame)
			{
				num3 = roundStartFame;
			}
			if (flag)
			{
				num += num3 - num2;
			}
			flag = !flag;
			num2 = num3;
			if ((i == frame.Count - 1) & flag)
			{
				num += world.CommandFrame - num2;
			}
		}
		return num;
	}

	private static string GetPlayerKillMonsterCountWithRoleAndType(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			string item = $"{roleStatisDetail.RoleId}:{roleStatisDetail.StatisList[10]}-{roleStatisDetail.StatisList[11]}-{roleStatisDetail.StatisList[12]}-{roleStatisDetail.StatisList[13]}";
			list.Add(item);
		}
		return string.Join(",", list);
	}

	private static string GetPlayerKillMonsterCountWithRoleAndType2(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			string item = $"{roleStatisDetail.RoleId}:{roleStatisDetail.StatisList[10]}-{roleStatisDetail.StatisList[44]}-{roleStatisDetail.StatisList[11]}-{roleStatisDetail.StatisList[12]}-{roleStatisDetail.StatisList[13]}";
			list.Add(item);
		}
		return string.Join(",", list);
	}

	private static string GetPlayerDamage2Monster(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			foreach (KeyValuePair<int, List<AliveCounter>> item in gameStaticsDetailComponent.TryGetAliveHurtCountInfo(roleEntityId).TotalDamageRecord)
			{
				foreach (AliveCounter item2 in item.Value)
				{
					if (item2.DamageEntityType == EDamageEntityType.Normal)
					{
						num2 += item2.Counter;
					}
					else if (item2.DamageEntityType == EDamageEntityType.Elite)
					{
						num3 += item2.Counter;
					}
					else if (item2.DamageEntityType == EDamageEntityType.Boss)
					{
						num4 += item2.Counter;
					}
					num += item2.Counter;
				}
			}
		}
		return $"{num}-{num2}-{num3}-{num4}";
	}

	private static string GetPlayerDamage2Monster2(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += (float)roleStatisDetail.StatisList[60];
			num2 += (float)roleStatisDetail.StatisList[61];
			num3 += (float)roleStatisDetail.StatisList[62];
			num4 += (float)roleStatisDetail.StatisList[63];
			num5 += (float)roleStatisDetail.StatisList[64];
		}
		return $"{num}-{num2}-{num3}-{num4}-{num5}";
	}

	private static string GetRoleDamage2Monster(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComponent.TryGetAliveHurtCountInfo(roleEntityId);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			foreach (KeyValuePair<int, List<AliveCounter>> item in aliveHurtCountInfo.TotalDamageRecord)
			{
				foreach (AliveCounter item2 in item.Value)
				{
					if (item2.DamageEntityType == EDamageEntityType.Normal)
					{
						num2 += item2.Counter;
					}
					else if (item2.DamageEntityType == EDamageEntityType.Elite)
					{
						num3 += item2.Counter;
					}
					else if (item2.DamageEntityType == EDamageEntityType.Boss)
					{
						num4 += item2.Counter;
					}
					num += item2.Counter;
				}
			}
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			if (roleStatisDetail.RoleId != 0)
			{
				list.Add($"{roleStatisDetail.RoleId}:{num}-{num2}-{num3}-{num4}");
			}
		}
		return string.Join(",", list);
	}

	private static float GetPlayerFirstBeDamage(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = float.MaxValue;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComponent.TryGetAliveHurtCountInfo(roleEntityId);
			if (aliveHurtCountInfo.firstDamageFrame < num)
			{
				num = aliveHurtCountInfo.firstDamageFrame;
			}
		}
		return num;
	}

	private static int GetWarmGameWay(World world)
	{
		return world.WarmGameWay;
	}

	private static Dictionary<string, float> GetPlayerRoleUseTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			dictionary.Add(roleStatisDetail.RoleId.ToString(), roleStatisDetail.TotalUseTime);
		}
		return dictionary;
	}

	private static int GetBattleResult(World world, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		if (!singletonComponent.ShouldBattleEnd(world))
		{
			return 999;
		}
		uint num = singletonComponent.DetermineFinalWinningGroup();
		if (num == 999)
		{
			return 0;
		}
		if (num == playerStaticsDetail.TeamId)
		{
			return 1;
		}
		return -1;
	}

	private static Dictionary<string, float> GetPlayerRoleSurvivalTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			dictionary.Add(roleStatisDetail.RoleId.ToString(), roleStatisDetail.TotalLifeSpanTime);
		}
		return dictionary;
	}

	private static string GetPlayerRoleDistanceMoved(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			list.Add($"{roleStatisDetail.RoleId}_{roleStatisDetail.RoleTotalDistanceMoved}");
		}
		return string.Join(",", list);
	}

	private static float GetPlayerRoleTotalDistanceMoved(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.RoleTotalDistanceMoved;
		}
		return num;
	}

	private static float GetPlayerDamageDistance(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		float num2 = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num2 += (float)roleStatisDetail.StatisList[46];
			num += (float)roleStatisDetail.StatisList[35];
		}
		if (!(num2 > 0f))
		{
			return 0f;
		}
		return num / num2;
	}

	private static int GetSelfTotalDamage(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[19];
		}
		return num;
	}

	private static string GetSelfDamageAttackPvp(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[19];
			num2 += roleStatisDetail.StatisList[20];
			num3 += roleStatisDetail.StatisList[36];
			num4 += roleStatisDetail.StatisList[21];
		}
		return $"{num}_{num2}_{num3}_{num4}";
	}

	private static string GetSelfDamageTakenPvp(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[14];
			num2 += roleStatisDetail.StatisList[37];
			num3 += roleStatisDetail.StatisList[39];
			num4 += roleStatisDetail.StatisList[38];
		}
		return $"{num}_{num2}_{num3}_{num4}";
	}

	private static string GetSelfDamageTakenPve(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[14];
			num2 += roleStatisDetail.StatisList[40];
			num3 += roleStatisDetail.StatisList[41];
			num4 += roleStatisDetail.StatisList[42];
			num5 += roleStatisDetail.StatisList[43];
		}
		return $"{num}_{num2}_{num3}_{num4}_{num5}";
	}

	private static string GetDamageAttackOnHealthPvp(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[56];
			num2 += roleStatisDetail.StatisList[57];
			num3 += roleStatisDetail.StatisList[59];
			num4 += roleStatisDetail.StatisList[58];
		}
		return $"{num}_{num2}_{num3}_{num4}";
	}

	private static string GetRatingInfo(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = "_";
		Dictionary<int, int> ratingPropertyDic = playerStaticsDetail.RatingPropertyDic;
		stringBuilder.Append(ratingPropertyDic.TryGetValue(14, out var value2) ? value2 : 0);
		for (int i = 1; i < 14; i++)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(ratingPropertyDic.TryGetValue(i, out var value3) ? value3 : 0);
		}
		return stringBuilder.ToString();
	}

	private static string GetDamageAttackOnArmorPvp(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[52];
			num2 += roleStatisDetail.StatisList[53];
			num3 += roleStatisDetail.StatisList[55];
			num4 += roleStatisDetail.StatisList[54];
		}
		return $"{num}_{num2}_{num3}_{num4}";
	}

	private static int GetSelfDamageTakenAll(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[14];
		}
		return num;
	}

	private static int GetPlayerHealingGivenToOthers(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[30];
		}
		return num;
	}

	private static int GetPlayerSelfHealingReceived(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[28];
		}
		return num;
	}

	private static string GetPlayerHealingStat_113(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[30];
			num2 += roleStatisDetail.StatisList[65];
			num3 += roleStatisDetail.StatisList[66];
			num4 += roleStatisDetail.StatisList[67];
			num5 += roleStatisDetail.StatisList[68];
		}
		return $"{num}_{num2}_{num3}_{num4}_{num5}";
	}

	private static string GetPlayerHealedStat_114(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[28];
			num2 += roleStatisDetail.StatisList[69];
			num3 += roleStatisDetail.StatisList[70];
			num4 += roleStatisDetail.StatisList[71];
			num5 += roleStatisDetail.StatisList[72];
		}
		return $"{num}_{num2}_{num3}_{num4}_{num5}";
	}

	private static int GetPlayerSelfArmorRecovery(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[51];
		}
		return num;
	}

	private static int GetPlayerUltraSkillTriggers(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[8];
		}
		return num;
	}

	private static int GetPlayerPassiveSkillTriggers(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[26];
		}
		return num;
	}

	private static string GetPlayerUltraSkillTriggersEachRole(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (AbilityStatisDetail abilityStatisDetail in gameStaticsDetailComponent.TryGetPlayerStatisDetail(playerStaticsDetail.PlayerEntityId).AbilityStatisDetailList)
		{
			list.Add($"{abilityStatisDetail.AbilityId}_{abilityStatisDetail.useCount}_{abilityStatisDetail.damageTotal}_{abilityStatisDetail.damageToPlayer}_{abilityStatisDetail.damageToSoldier}_{abilityStatisDetail.damageToTurret}");
		}
		return string.Join(",", list);
	}

	private static string GetPlayerPassiveSkillTriggersEachRole(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		foreach (uint roleId in playerStaticsDetail.RoleIds)
		{
			if (service.GetTables().TbRoleBase.DataMap.TryGetValue((int)roleId, out var value))
			{
				list2.AddRange(value.DefaultSkill);
			}
		}
		PlayerStatisDetail playerStatisDetail = gameStaticsDetailComponent.TryGetPlayerStatisDetail(playerStaticsDetail.PlayerEntityId);
		foreach (int item in list2)
		{
			if (playerStatisDetail.BDDamageStatisDetailDict.TryGetValue(item, out BDDamageStatisDetail value2))
			{
				list.Add($"{value2.BDid}_{value2.useCount}_{value2.damageTotal}_{value2.damageToPlayer}_{value2.damageToSoldier}_{value2.damageToTurret}");
			}
		}
		return string.Join(",", list);
	}

	private static string GetPlayerStatisBDList(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			list.Add($"{roleStatisDetail.RoleId}_{string.Join('_', roleStatisDetail.StatisBDList)}");
		}
		return string.Join(",", list);
	}

	private static Dictionary<string, string> GetRoleBulletCreateStatics(GameStaticsDetailComponent gameStaticsDetailComp, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(roleEntityId);
			foreach (KeyValuePair<int, BulletData> item in roleStatisDetail.RoleBulletDataCollection)
			{
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key.ToString());
				string key = stringBuilder.ToString();
				stringBuilder.Clear();
				stringBuilder2.Append(item.Value.CommonData.CreateTimes);
				string value = stringBuilder2.ToString();
				stringBuilder2.Clear();
				dictionary.TryAdd(key, value);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> GetRoleBulletTotalHitStatics(GameStaticsDetailComponent gameStaticsDetailComp, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(roleEntityId);
			foreach (KeyValuePair<int, BulletData> item in roleStatisDetail.RoleBulletDataCollection)
			{
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key.ToString());
				string key = stringBuilder.ToString();
				stringBuilder.Clear();
				stringBuilder2.Append(item.Value.DamageTargetTotalData.TotalHitTimes);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Role) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Role].TotalHitTimes : 0);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Monster) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Monster].TotalHitTimes : 0);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Turret) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Turret].TotalHitTimes : 0);
				string value = stringBuilder2.ToString();
				stringBuilder2.Clear();
				dictionary.TryAdd(key, value);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> GetRoleBulletTotalWeaknessHitStatics(GameStaticsDetailComponent gameStaticsDetailComp, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(roleEntityId);
			foreach (KeyValuePair<int, BulletData> item in roleStatisDetail.RoleBulletDataCollection)
			{
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key.ToString());
				string key = stringBuilder.ToString();
				stringBuilder.Clear();
				stringBuilder2.Append(item.Value.DamageTargetTotalData.TotalWeaknessHitTimes);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Role) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Role].TotalWeaknessHitTimes : 0);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Monster) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Monster].TotalWeaknessHitTimes : 0);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Turret) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Turret].TotalWeaknessHitTimes : 0);
				string value = stringBuilder2.ToString();
				stringBuilder2.Clear();
				dictionary.TryAdd(key, value);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> GetRoleBulletTotalDamageStatics(GameStaticsDetailComponent gameStaticsDetailComp, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(roleEntityId);
			foreach (KeyValuePair<int, BulletData> item in roleStatisDetail.RoleBulletDataCollection)
			{
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key.ToString());
				string key = stringBuilder.ToString();
				stringBuilder.Clear();
				stringBuilder2.Append(item.Value.DamageTargetTotalData.TotalDamage);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Role) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Role].TotalDamage : 0f);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Monster) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Monster].TotalDamage : 0f);
				stringBuilder2.Append("_");
				stringBuilder2.Append(item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Turret) ? item.Value.DamageTargetTypeDataDic[EntityTargetType.Turret].TotalDamage : 0f);
				string value = stringBuilder2.ToString();
				stringBuilder2.Clear();
				dictionary.TryAdd(key, value);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> GetRoleBulletAverageDamageDistanceStatics(GameStaticsDetailComponent gameStaticsDetailComp, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(roleEntityId);
			foreach (KeyValuePair<int, BulletData> item in roleStatisDetail.RoleBulletDataCollection)
			{
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key.ToString());
				string key = stringBuilder.ToString();
				stringBuilder.Clear();
				float value = 0f;
				if (item.Value.DamageTargetTotalData.TotalDistance != 0f)
				{
					value = item.Value.DamageTargetTotalData.TotalDistance / item.Value.DamageTargetTotalData.TotalTimes;
				}
				float value2 = 0f;
				if (item.Value.DamageTargetTotalData.TotalDistance != 0f)
				{
					value2 = (item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Role) ? (item.Value.DamageTargetTypeDataDic[EntityTargetType.Role].TotalDistance / item.Value.DamageTargetTypeDataDic[EntityTargetType.Role].TotalTimes) : 0f);
				}
				float value3 = 0f;
				if (item.Value.DamageTargetTotalData.TotalDistance != 0f)
				{
					value3 = (item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Monster) ? (item.Value.DamageTargetTypeDataDic[EntityTargetType.Monster].TotalDistance / item.Value.DamageTargetTypeDataDic[EntityTargetType.Monster].TotalTimes) : 0f);
				}
				float value4 = 0f;
				if (item.Value.DamageTargetTotalData.TotalDistance != 0f)
				{
					value4 = (item.Value.DamageTargetTypeDataDic.ContainsKey(EntityTargetType.Turret) ? (item.Value.DamageTargetTypeDataDic[EntityTargetType.Turret].TotalDistance / item.Value.DamageTargetTypeDataDic[EntityTargetType.Turret].TotalTimes) : 0f);
				}
				stringBuilder2.Append(value);
				stringBuilder2.Append("_");
				stringBuilder2.Append(value2);
				stringBuilder2.Append("_");
				stringBuilder2.Append(value3);
				stringBuilder2.Append("_");
				stringBuilder2.Append(value4);
				string value5 = stringBuilder2.ToString();
				stringBuilder2.Clear();
				dictionary.TryAdd(key, value5);
			}
		}
		return dictionary;
	}

	private static int GetPlayerHitCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[46];
		}
		return num;
	}

	private static int GetPlayerWeaknessCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[48];
		}
		return num;
	}

	private static void GetTeamTurret(World world, ARAMGameModeComponent aramGameModeComp, Entity roleEntity, out int ourGroupKillTurretNum, out int enemyGroupKillTurretNum)
	{
		ourGroupKillTurretNum = 0;
		enemyGroupKillTurretNum = 0;
		int num = (int)(TeamUtils.GetTeamGroupId(world, roleEntity) - 1);
		for (int i = 0; i < aramGameModeComp.TeamTurretList.Count; i++)
		{
			if (num == i)
			{
				ourGroupKillTurretNum = aramGameModeComp.TeamTurretList.get_Item(i).KillTurretCount;
			}
			else
			{
				enemyGroupKillTurretNum = aramGameModeComp.TeamTurretList.get_Item(i).KillTurretCount;
			}
		}
	}

	private static (int, int, int) GetRoleKDA(Entity roleEntity)
	{
		GameStatisticDataComponent component = roleEntity.GetComponent<GameStatisticDataComponent>();
		if (component == null)
		{
			return (0, 0, 0);
		}
		if (component.StatisList.Count < 2)
		{
			return (0, 0, 0);
		}
		int item = component.StatisList.get_Item(0);
		int item2 = component.StatisList.get_Item(1);
		int item3 = component.StatisList.get_Item(2);
		return (item, item2, item3);
	}

	private static string GetAllRoleKDA(GameStaticsDetailComponent gameStaticsDetailComp, uint playerId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RoleStatisDetail value in gameStaticsDetailComp.RoleStatisDict.Values)
		{
			if (playerId == value.PlayerEntityId)
			{
				int num = value.StatisList[9];
				int num2 = value.StatisList[2];
				int num3 = value.StatisList[3];
				stringBuilder.Append($"{value.RoleId}:{num}-{num2}-{num3},");
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetPlayerKDA(GameStaticsDetailComponent gameStaticsDetailComp, uint playerId)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (RoleStatisDetail value in gameStaticsDetailComp.RoleStatisDict.Values)
		{
			if (playerId == value.PlayerEntityId)
			{
				num += value.StatisList[9];
				num2 += value.StatisList[2];
				num3 += value.StatisList[3];
			}
		}
		return $"{num}-{num2}-{num3}";
	}

	private static string GetPlayerMonsterKDA(GameStaticsDetailComponent gameStaticsDetailComp, uint playerId)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (RoleStatisDetail value in gameStaticsDetailComp.RoleStatisDict.Values)
		{
			if (playerId == value.PlayerEntityId)
			{
				num += value.StatisList[10];
				num2 += value.StatisList[2];
				num3 += value.StatisList[3];
			}
		}
		return $"{num}-{num2}-{num3}";
	}

	private static (string, string) GetTeamTurretSituation(World world, ARAMGameModeComponent aramGameModeComp, uint curGroupId, string separatorStr = ",")
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = (int)(curGroupId - 1);
		for (int i = 0; i < aramGameModeComp.TeamTurretList.Count; i++)
		{
			if (num != i)
			{
				continue;
			}
			ARAMTeamData aRAMTeamData = aramGameModeComp.TeamTurretList.get_Item(i);
			foreach (int item in aRAMTeamData.BeKilledTurrentRecord)
			{
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.Append(separatorStr);
				}
				stringBuilder2.Append(item);
			}
			foreach (KeyValuePair<uint, int> item2 in aRAMTeamData.TurretEntityDic)
			{
				Entity entity = world.GetEntity(item2.Key);
				if (entity == null)
				{
					continue;
				}
				TurretAvatarInfoComponent component = entity.GetComponent<TurretAvatarInfoComponent, Game>();
				if (component != null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(separatorStr);
					}
					stringBuilder.Append(component.UniqueID);
				}
			}
		}
		return (stringBuilder.ToString(), stringBuilder2.ToString());
	}

	private static (string, string) GetTeamDragonSituation(World world, ARAMGameModeComponent aramGameModeComp, uint curGroupId, string separatorStr = ",")
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = (int)(curGroupId - 1);
		if (num >= 0 && num < aramGameModeComp.TeamTurretList.Count)
		{
			for (int i = 0; i < aramGameModeComp.TeamTurretList.Count; i++)
			{
				StringBuilder stringBuilder3 = ((num == i) ? stringBuilder : stringBuilder2);
				foreach (KeyValuePair<int, uint> item in aramGameModeComp.TeamTurretList.get_Item(i).HasKillDragonRecord)
				{
					if (stringBuilder3.Length > 0)
					{
						stringBuilder3.Append(separatorStr);
					}
					stringBuilder3.Append(item.Key);
					stringBuilder3.Append(":");
					stringBuilder3.Append(item.Value);
				}
			}
		}
		return (stringBuilder.ToString(), stringBuilder2.ToString());
	}

	private static string stringGetTeamRealPeer(World world, uint curGroupId, bool selfGroup, string separatorStr = ",")
	{
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>(createNew: false);
		GameStaticsDetailComponent singletonComponent2 = world.GetSingletonComponent<GameStaticsDetailComponent>(createNew: false);
		SingletonPlayerStateComponent singletonComponent3 = world.GetSingletonComponent<SingletonPlayerStateComponent>(createNew: false);
		int num = 0;
		int num2 = 0;
		if (singletonComponent == null || singletonComponent2 == null || singletonComponent3 == null)
		{
			return "0" + separatorStr + "0";
		}
		VersionList<uint> versionList = singletonComponent.AllCacheConnectPeerPlayerIDs ?? new VersionList<uint>();
		for (int i = 0; i < versionList.Count; i++)
		{
			uint playerEntityIdByPlayerId = PawnUtil.GetPlayerEntityIdByPlayerId(world, versionList.get_Item(i));
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntityIdByPlayerId);
			bool flag = teamGroupId == curGroupId;
			if ((selfGroup & flag) || (!selfGroup && teamGroupId != curGroupId))
			{
				num2++;
				num++;
			}
		}
		foreach (uint connectedRealButAIPlayer in singletonComponent3._connectedRealButAIPlayers)
		{
			uint num3 = singletonComponent2.TryGetPlayerPermanentStaticsDetailByPlayerId(connectedRealButAIPlayer)?.GroupId ?? 0;
			if (num3 == 0)
			{
				uint playerEntityIdByPlayerId2 = PawnUtil.GetPlayerEntityIdByPlayerId(world, connectedRealButAIPlayer);
				num3 = TeamUtils.GetTeamGroupId(world, playerEntityIdByPlayerId2);
			}
			bool flag2 = num3 == curGroupId;
			if ((selfGroup & flag2) || (!selfGroup && num3 != curGroupId))
			{
				num++;
			}
		}
		return $"{num}{separatorStr}{num2}";
	}

	private static string stringGetAllTeamRealPeer(World world, string separatorStr = ",")
	{
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>(createNew: false);
		GameStaticsDetailComponent singletonComponent2 = world.GetSingletonComponent<GameStaticsDetailComponent>(createNew: false);
		SingletonPlayerStateComponent singletonComponent3 = world.GetSingletonComponent<SingletonPlayerStateComponent>(createNew: false);
		if (singletonComponent == null || singletonComponent2 == null || singletonComponent3 == null)
		{
			return string.Empty;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in singletonComponent2.PlayerPermanentStaticsDetail)
		{
			if (item.Value.TeamId != 0)
			{
				hashSet.Add(item.Value.TeamId);
			}
		}
		VersionList<uint> versionList = singletonComponent.ConnectedPeerPlayerIDs ?? new VersionList<uint>();
		VersionList<uint> versionList2 = singletonComponent.AllCacheConnectPeerPlayerIDs ?? new VersionList<uint>();
		for (int i = 0; i < versionList2.Count; i++)
		{
			uint playerEntityIdByPlayerId = PawnUtil.GetPlayerEntityIdByPlayerId(world, versionList2.get_Item(i));
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntityIdByPlayerId);
			if (teamGroupId != 0)
			{
				hashSet.Add(teamGroupId);
			}
		}
		List<string> list = new List<string>();
		foreach (uint item2 in hashSet.OrderBy((uint x) => x))
		{
			int num = 0;
			int num2 = 0;
			for (int num3 = 0; num3 < versionList2.Count; num3++)
			{
				uint num4 = versionList2.get_Item(num3);
				uint playerEntityIdByPlayerId2 = PawnUtil.GetPlayerEntityIdByPlayerId(world, num4);
				if (TeamUtils.GetTeamGroupId(world, playerEntityIdByPlayerId2) == item2)
				{
					num2++;
					if (versionList.Contains(num4))
					{
						num++;
					}
				}
			}
			list.Add($"{item2}:{num2}_{num}");
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			stringBuilder.Append(list[num5]);
			if (num5 < list.Count - 1)
			{
				stringBuilder.Append(separatorStr);
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetTeamKD(GameStaticsDetailComponent gameStaticsDetailComp, uint groupId)
	{
		int num = 0;
		int num2 = 0;
		foreach (RoleStatisDetail value in gameStaticsDetailComp.RoleStatisDict.Values)
		{
			if (groupId == value.GroupId)
			{
				num += value.StatisList[9];
				num2 += value.StatisList[2];
			}
		}
		return $"{num}-{num2}";
	}

	private static List<int> GetRoleBuffList(Entity roleEntity)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		BuffComponent component = roleEntity.GetComponent<BuffComponent, Game>();
		if (component != null)
		{
			foreach (BuffBase buffInstance in component.AppendBuffData.buffInstanceList)
			{
				list.Add(buffInstance.buffModel.BuffId);
			}
			return list;
		}
		return null;
	}

	private static int GetPlayerDashCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		int num = 0;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			num += roleStatisDetail.StatisList[50];
		}
		return num;
	}

	private static string GetPlayerInteractSuccessNum(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			if (roleStatisDetail.InteractSuccessDic.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in roleStatisDetail.InteractSuccessDic)
			{
				stringBuilder.Clear();
				stringBuilder.Append(roleStatisDetail.RoleId.ToString());
				stringBuilder.Append("_");
				stringBuilder.Append(item.Key);
				stringBuilder.Append("_");
				stringBuilder.Append(item.Value);
				list.Add(stringBuilder.ToString());
			}
		}
		return string.Join(",", list);
	}

	private static List<int> GetPlayerUsePortalTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<int> list = new List<int>();
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			if (roleStatisDetail.PortalSuccessList.Count > 0)
			{
				list.AddRange(roleStatisDetail.PortalSuccessList);
			}
		}
		return list;
	}

	private static float GetPlayerInCombatTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId);
			if (roleStatisDetail.InCombatTime > 0f)
			{
				num += roleStatisDetail.InCombatTime;
			}
		}
		return num;
	}

	private static float GetPlayerSettlementScore(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		foreach (uint roleEntityId in playerStaticsDetail.RoleEntityIds)
		{
			foreach (KeyValuePair<int, StagePlayerStatis> item in gameStaticsDetailComponent.TryGetRoleStatisDetail(roleEntityId).StagePlayerStatisDic)
			{
				num += item.Value.score;
			}
		}
		return num;
	}

	private static string GetRoundResultList(GameStaticsDetailComponent gameStaticsDetailComponent)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		foreach (uint roundVictoryTeam in gameStaticsDetailComponent.RoundVictoryTeamList)
		{
			stringBuilder.Clear();
			stringBuilder.Append(num);
			stringBuilder.Append(":");
			stringBuilder.Append(roundVictoryTeam);
			list.Add(stringBuilder.ToString());
			num++;
		}
		return string.Join(",", list);
	}

	private static string GetPlayerTeamWinCount(World world, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		int num = 0;
		if (singletonComponent.VictoryRoundsCountList.Count >= playerStaticsDetail.TeamId)
		{
			int num2 = (int)(playerStaticsDetail.TeamId - 1);
			if (num2 >= 0)
			{
				num = singletonComponent.VictoryRoundsCountList.get_Item(num2);
			}
		}
		return $"{singletonComponent.NumTotalRounds}-{singletonComponent.CurrentRound}-{num}";
	}

	public static void OnPlayerQuit(World world, Entity playerEntity)
	{
		Log.Publish($"[TrackingUtils] OnPlayerQuit : playerEntity:{playerEntity.ID}");
		if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_POI))
		{
			TryMarkBHPvEFinish(world, playerEntity.ID);
			return;
		}
		if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_LITE))
		{
			TryMarkBHPvE1201Finish(world, playerEntity.ID);
			return;
		}
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		AddTrackingEvent(world, eTrackingEventType.bh_pvp_finish, singletonComponent, playerEntity, null, out TrackingData _);
	}

	public static bool AddGlobalTrakingEvent(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStatisDetailComp, out TrackingData data)
	{
		data = new TrackingData();
		data.Properties = new List<ITrackingPropertyData>();
		GlobalPermanentStaticsDetail globalPermanentStaticsDetail = gameStatisDetailComp.GlobalPermanentStaticsDetail;
		if (globalPermanentStaticsDetail == null)
		{
			return false;
		}
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "server_time",
			data = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.Now.ToUnixTimeMilliseconds()).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff")
		});
		TrackingPropertyData<int> trackingPropertyData = new TrackingPropertyData<int>();
		trackingPropertyData.paramName = "extra_1";
		trackingPropertyData.data = singletonComponent.Net_SceneId;
		data.Properties.Add(trackingPropertyData);
		TrackingPropertyData<int> trackingPropertyData2 = new TrackingPropertyData<int>();
		trackingPropertyData2.paramName = "extra_2";
		trackingPropertyData2.data = singletonComponent.Net_ModeId;
		data.Properties.Add(trackingPropertyData2);
		TrackingPropertyData<int> trackingPropertyData3 = new TrackingPropertyData<int>();
		trackingPropertyData3.paramName = "extra_3";
		trackingPropertyData3.data = (int)world.GetSingletonComponent<NetworkBridge>().BattleId;
		data.Properties.Add(trackingPropertyData3);
		globalPermanentStaticsDetail.TrackingDataList.Add(data);
		return true;
	}

	public static void AddTrakingEventTowerDestoried(World world, GameStaticsDetailComponent gameStatisDetailComp, Entity turretEntity, Entity attacker)
	{
	}

	public static void AddTrakingEventDragonDestoried(World world, GameStaticsDetailComponent gameStatisDetailComp, Entity dragonEntity, Entity attacker)
	{
	}

	public static void TryMarkBHPvERoomIn(World world, Entity playerEntity)
	{
	}

	public static void TryMarkBHPvERoomOut(World world, Entity playerEntity)
	{
	}

	public static void TryMarkBHPvEPlayerDie(World world, Entity playerEntity, int monsterInstanceId = 0)
	{
	}

	public static void TryMarkBHPvEPlayerResu(World world, Entity playerEntity, int itemId = 0, int itemOldCount = 0, int itemNewCount = 0)
	{
	}

	public static void TryMarkBHPvEOpenChest(World world, Entity playerEntity, int chestId, int attachId, List<int>? dropList)
	{
	}

	public static void TryMarkBHPvELevelUp(World world, Entity playerEntity, string beforeLevelData)
	{
	}

	public static void AddTrakingEvent_ShopBuy(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, int goodsId, InGameGoodsType goodsType, int goodsNum, ePurchaseType purchaseType, int frontCurrencyNum, int afterCurrencyNum = -1)
	{
		AddTrackingEvent(world, eTrackingEventType.bh_pvp_shopbuy, gameStaticsDetailComp, playerEntity, null, out TrackingData data, afterCurrencyNum);
		SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
		if (goodsType == InGameGoodsType.Respawn)
		{
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_20",
				data = -1
			});
			return;
		}
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_20",
			data = (int)goodsType
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_21",
			data = goodsId
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_22",
			data = goodsNum
		});
		int data2 = 0;
		if ((purchaseType & ePurchaseType.AI) > ePurchaseType.Normal)
		{
			data2 = 2;
		}
		else if ((purchaseType & ePurchaseType.QuickBuy) > ePurchaseType.Normal)
		{
			data2 = 1;
		}
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_23",
			data = data2
		});
	}

	public static void AddTrakingEvent_ShopSell(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, int goodsId, int goodsType, int goodsNum, int frontCurrencyNum, int afterCurrencyNum = -1)
	{
		AddTrackingEvent(world, eTrackingEventType.bh_pvp_sellitem, gameStaticsDetailComp, playerEntity, null, out TrackingData data, afterCurrencyNum);
		SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_20",
			data = goodsType
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_21",
			data = goodsId
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_22",
			data = goodsNum
		});
	}

	public static void AddTrakingEvent_ShopRefresh(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, bool isFree, int cost, int refreshTimes, int frontCurrencyNum)
	{
		AddTrackingEvent(world, eTrackingEventType.bh_pvp_shoprefresh, gameStaticsDetailComp, playerEntity, null, out TrackingData data);
		SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
		data.Properties.Add(new TrackingPropertyData<bool>
		{
			paramName = "extra_20",
			data = isFree
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_21",
			data = cost
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_22",
			data = refreshTimes
		});
	}

	public static void AddTrakingEvent_KillRole(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity attackerEntity, Entity casualtyEntity, int frontCurrencyNum)
	{
		if (!GameModeUtils.IsPVPMode(world))
		{
			return;
		}
		RoleAvatarInfoComponent component = attackerEntity.GetComponent<RoleAvatarInfoComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = world.GetEntity(component.PlayerEntityId);
		RoleAvatarInfoComponent component2 = casualtyEntity.GetComponent<RoleAvatarInfoComponent>();
		if (component2 != null)
		{
			AddTrackingEvent(world, eTrackingEventType.bh_pvp_playerkill, gameStaticsDetailComp, entity, casualtyEntity, out TrackingData data);
			SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
			BaseCombatActorComponent component3 = casualtyEntity.GetComponent<BaseCombatActorComponent, Game>();
			if (component3 != null)
			{
				int killScore = component3.BaseCombatActor.GetKillScore();
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_21",
					data = killScore
				});
			}
			uint data2 = 0u;
			if (!casualtyEntity.HasTag(35))
			{
				data2 = component2.PlayerId;
			}
			data.Properties.Add(new TrackingPropertyData<uint>
			{
				paramName = "extra_22",
				data = data2
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_23",
				data = GetTeamLevelInfoByGroup(world, TeamUtils.GetTeamGroupId(world, casualtyEntity))
			});
			data.Properties.Add(new TrackingPropertyData<List<int>>
			{
				paramName = "extra_24",
				data = GetRoleBuffList(casualtyEntity)
			});
			GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
			if (singletonComponent != null)
			{
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_25",
					data = BackPackUtils.GetItemNum(world, casualtyEntity, singletonComponent.CurrencyID)
				});
			}
			(int, int, int) roleKDA = GetRoleKDA(attackerEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_28",
				data = $"{roleKDA.Item1}-{roleKDA.Item2}-{roleKDA.Item3}"
			});
			(int, int, int) roleKDA2 = GetRoleKDA(casualtyEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_30",
				data = $"{roleKDA2.Item1}-{roleKDA2.Item2}-{roleKDA2.Item3}"
			});
		}
	}

	public static void AddTrakingEvent_Assist(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity attackerEntity, Entity casualtyEntity, int frontCurrencyNum)
	{
		if (!GameModeUtils.IsPVPMode(world))
		{
			return;
		}
		RoleAvatarInfoComponent component = attackerEntity.GetComponent<RoleAvatarInfoComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = world.GetEntity(component.PlayerEntityId);
		RoleAvatarInfoComponent component2 = attackerEntity.GetComponent<RoleAvatarInfoComponent>();
		if (component2 != null)
		{
			AddTrackingEvent(world, eTrackingEventType.bh_pvp_playerassist, gameStaticsDetailComp, entity, casualtyEntity, out TrackingData data);
			SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
			uint data2 = 0u;
			if (!casualtyEntity.HasTag(35))
			{
				data2 = component2.PlayerId;
			}
			data.Properties.Add(new TrackingPropertyData<uint>
			{
				paramName = "extra_22",
				data = data2
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_23",
				data = GetTeamLevelInfoByGroup(world, TeamUtils.GetTeamGroupId(world, casualtyEntity))
			});
			data.Properties.Add(new TrackingPropertyData<List<int>>
			{
				paramName = "extra_24",
				data = GetRoleBuffList(casualtyEntity)
			});
			GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
			if (singletonComponent != null)
			{
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_25",
					data = BackPackUtils.GetItemNum(world, casualtyEntity, singletonComponent.CurrencyID)
				});
			}
			(int, int, int) roleKDA = GetRoleKDA(attackerEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_28",
				data = $"{roleKDA.Item1}-{roleKDA.Item2}-{roleKDA.Item3}"
			});
			(int, int, int) roleKDA2 = GetRoleKDA(casualtyEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_30",
				data = $"{roleKDA2.Item1}-{roleKDA2.Item2 + 1}-{roleKDA2.Item3}"
			});
		}
	}

	public static void AddTrakingEvent_PlayerDie(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity deadPlayerEntity, Entity? killEntity, eDeadType deadType, int frontCurrencyNum)
	{
		if (!GameModeUtils.IsPVPMode(world))
		{
			return;
		}
		AddTrackingEvent(world, eTrackingEventType.bh_pvp_playerdie, gameStaticsDetailComp, deadPlayerEntity, null, out TrackingData data);
		SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_22",
			data = (int)deadType
		});
		uint data2 = 0u;
		if (killEntity != null && !killEntity.HasTag(35))
		{
			RoleAvatarInfoComponent component = killEntity.GetComponent<RoleAvatarInfoComponent>();
			if (component != null)
			{
				data2 = component.PlayerId;
			}
		}
		data.Properties.Add(new TrackingPropertyData<uint>
		{
			paramName = "extra_23",
			data = data2
		});
	}

	public static void AddTrakingEvent_Resurrect(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, bool isAutoRespawn, int frontCurrencyNum)
	{
		if (GameModeUtils.IsPVPMode(world))
		{
			AddTrackingEvent(world, eTrackingEventType.bh_pvp_playerresu, gameStaticsDetailComp, playerEntity, null, out TrackingData data);
			SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_22",
				data = (isAutoRespawn ? 1 : 2)
			});
		}
	}

	public static void AddTrakingEvent_LevelUp(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, int oldExp, int newExp, int frontCurrencyNum)
	{
		if (GameModeUtils.IsPVPMode(world))
		{
			AddTrackingEvent(world, eTrackingEventType.bh_pvp_levelup, gameStaticsDetailComp, playerEntity, null, oldExp, newExp, -1, IsTrackBot: false, out TrackingData data);
			SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
		}
	}

	public static void AddTrakingEvent_OpenBox(World world, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, int boxId, int frontCurrencyNum)
	{
		if (GameModeUtils.IsPVPMode(world))
		{
			AddTrackingEvent(world, eTrackingEventType.bh_pvp_openchest, gameStaticsDetailComp, playerEntity, null, out TrackingData data);
			SetFrontCurrencyDataProperty(world, gameStaticsDetailComp, data, frontCurrencyNum);
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_20",
				data = boxId
			});
		}
	}

	public static bool AddTrackingEvent(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, Entity _otherEntity, out TrackingData data, int afterCurrency = -1, bool IsTrackBot = false)
	{
		return AddTrackingEvent(world, eventType, gameStaticsDetailComp, playerEntity, _otherEntity, 0, 0, afterCurrency, IsTrackBot, out data);
	}

	private static bool CheckBotAddTrack(World world, Entity playerEntity, eTrackingEventType eventType, bool IsTrackBot)
	{
		return !BotUtility.GetIsAiPlayer(world, playerEntity.ID);
	}

	private static bool AddTrackingEvent(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, Entity _otherEntity, int oldExp, int newExp, int afterCurrency, bool IsTrackBot, out TrackingData data)
	{
		data = new TrackingData();
		data.Properties = new List<ITrackingPropertyData>();
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		if (playerEntity == null)
		{
			return false;
		}
		if (!CheckBotAddTrack(world, playerEntity, eventType, IsTrackBot))
		{
			return false;
		}
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = gameStaticsDetailComp.TryGetPlayerPermanentStaticsDetail(playerEntity.ID);
		if (playerPermanentStaticsDetail == null)
		{
			return false;
		}
		GameFaceDataComponent singletonComponent2 = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent2 == null)
		{
			return false;
		}
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "server_time",
			data = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.Now.ToUnixTimeMilliseconds()).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff")
		});
		TrackingPropertyData<int> trackingPropertyData = new TrackingPropertyData<int>();
		trackingPropertyData.paramName = "extra_1";
		trackingPropertyData.data = singletonComponent2.Net_SceneId;
		data.Properties.Add(trackingPropertyData);
		TrackingPropertyData<int> trackingPropertyData2 = new TrackingPropertyData<int>();
		trackingPropertyData2.paramName = "extra_2";
		trackingPropertyData2.data = singletonComponent2.Net_ModeId;
		data.Properties.Add(trackingPropertyData2);
		TrackingPropertyData<string> trackingPropertyData3 = new TrackingPropertyData<string>();
		trackingPropertyData3.paramName = "extra_3";
		trackingPropertyData3.data = GetCurrentPlayerRoleBaseData(world, playerPermanentStaticsDetail);
		data.Properties.Add(trackingPropertyData3);
		TrackingPropertyData<int> trackingPropertyData4 = new TrackingPropertyData<int>();
		trackingPropertyData4.paramName = "extra_4";
		trackingPropertyData4.data = (int)world.GetSingletonComponent<NetworkBridge>().BattleId;
		data.Properties.Add(trackingPropertyData4);
		uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
		TrackingPropertyData<uint> trackingPropertyData5 = new TrackingPropertyData<uint>();
		trackingPropertyData5.paramName = "extra_5";
		trackingPropertyData5.data = playerPermanentStaticsDetail.GroupId;
		data.Properties.Add(trackingPropertyData5);
		uint data2 = 0u;
		uint enemyGroup = 0u;
		if (gameStaticsDetailComp.TeamStatisDict != null)
		{
			foreach (PlayerPermanentStaticsDetail value2 in gameStaticsDetailComp.PlayerPermanentStaticsDetail.Values)
			{
				if (value2.GroupId != playerPermanentStaticsDetail.GroupId)
				{
					data2 = value2.GroupId;
					enemyGroup = value2.TeamId;
					break;
				}
			}
		}
		TrackingPropertyData<int> trackingPropertyData6 = new TrackingPropertyData<int>();
		trackingPropertyData6.paramName = "extra_6";
		trackingPropertyData6.data = (int)data2;
		data.Properties.Add(trackingPropertyData6);
		switch (eventType)
		{
		case eTrackingEventType.bh_pvp_start_a:
			return false;
		case eTrackingEventType.bh_pvp_start_b:
			return false;
		case eTrackingEventType.bh_pvp_finish:
		{
			data.eventName = "bh_pvp_finish";
			SetPVPStartProperty(world, gameStaticsDetailComp, data, teamGroupId, enemyGroup);
			ARAMGameModeComponent singletonComponent3 = world.GetSingletonComponent<ARAMGameModeComponent>();
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_11",
				data = (float)(world.CommandFrame - singletonComponent.RoundStartFrame) * world.CurrentFrameCommandFrameInterval
			});
			PlayerPermanentStaticsDetail playerPermanentStaticsDetail2 = singletonComponent.TryGetPlayerPermanentStaticsDetail(playerEntity.ID);
			playerPermanentStaticsDetail2.CrossFrame = (float)world.CommandFrame - playerPermanentStaticsDetail2.QuitFrame;
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_12",
				data = playerPermanentStaticsDetail.CrossFrame * world.CurrentFrameCommandFrameInterval
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_13",
				data = GetTeamKD(gameStaticsDetailComp, teamGroupId)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_14",
				data = GetTeamLevelInfoByGroup(world, teamGroupId)
			});
			var (data3, data4) = GetTeamTurretSituation(world, singletonComponent3, teamGroupId);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_15",
				data = data3
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_16",
				data = data4
			});
			GetTeamTurret(world, singletonComponent3, playerEntity, out var ourGroupKillTurretNum, out var enemyGroupKillTurretNum);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_17",
				data = $"{ourGroupKillTurretNum}-{enemyGroupKillTurretNum}"
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_18",
				data = singletonComponent.GetTeamExpObtainRecord(world, teamGroupId)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_19",
				data = singletonComponent.GetTeamExpObtainWayInfo(world, teamGroupId)
			});
			data.Properties.Add(new TrackingPropertyData<uint>
			{
				paramName = "extra_20",
				data = gameStaticsDetailComp.GetTeamCoinObtainTotal(world, teamGroupId)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_21",
				data = GetPlayerKDA(gameStaticsDetailComp, playerEntity.ID)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_22",
				data = GetAllRoleKDA(gameStaticsDetailComp, playerEntity.ID)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_23",
				data = singletonComponent.GetPlayerCoinObtainRecord(world, playerEntity.ID)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_24",
				data = singletonComponent.GetPlayerCoinObtainWayInfo(world, playerEntity.ID)
			});
			uint teamId = playerPermanentStaticsDetail.TeamId;
			bool flag = singletonComponent.WinGroupId == teamId;
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_25",
				data = (playerPermanentStaticsDetail.Mvp ? (flag ? 1 : 2) : 0)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_26",
				data = playerPermanentStaticsDetail.PlayerQuitCount
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_27",
				data = playerPermanentStaticsDetail.PlayerQuit
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_28",
				data = GetPlayerQuantityOfAmmunitionConsumed(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_29",
				data = GetPlayerHitCount(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_30",
				data = GetPlayerWeaknessCount(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_31",
				data = GetPlayerAllDieCount(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_32",
				data = GetPlayerKillMonsterCount(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_33",
				data = GetSelfDamageAttackPvp(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_34",
				data = GetSelfDamageTakenPvp(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_35",
				data = GetPlayerHealingGivenToOthers(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_36",
				data = GetPlayerSelfHealingReceived(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_37",
				data = GetPlayerUltraSkillTriggers(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_38",
				data = GetPlayerPassiveSkillTriggers(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_39",
				data = GetPlayerRoleTotalDistanceMoved(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_40",
				data = GetPlayerDamageDistance(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
			{
				paramName = "extra_41",
				data = GetRoleBulletCreateStatics(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
			{
				paramName = "extra_42",
				data = GetRoleBulletTotalHitStatics(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
			{
				paramName = "extra_43",
				data = GetRoleBulletTotalWeaknessHitStatics(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
			{
				paramName = "extra_44",
				data = GetRoleBulletTotalDamageStatics(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
			{
				paramName = "extra_45",
				data = GetRoleBulletAverageDamageDistanceStatics(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, float>>
			{
				paramName = "extra_46",
				data = GetPlayerRoleSurvivalTime(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_47",
				data = GetPlayerUltraSkillTriggersEachRole(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_48",
				data = GetPlayerPassiveSkillTriggersEachRole(world, gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_49",
				data = GetPlayerRoleDistanceMoved(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<Dictionary<string, float>>
			{
				paramName = "extra_50",
				data = GetPlayerRoleUseTime(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_51",
				data = GetBattleResult(world, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_59",
				data = GetBDDamage(world, playerEntity.ID, singletonComponent)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_60",
				data = GetRatingInfo(singletonComponent, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_61",
				data = GetDamageAttackOnHealthPvp(singletonComponent, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_62",
				data = GetDamageAttackOnArmorPvp(singletonComponent, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_63",
				data = GetPlayerSelfArmorRecovery(singletonComponent, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_64",
				data = GetPlayerDashCount(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_65",
				data = GetPlayerInteractSuccessNum(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<uint>
			{
				paramName = "extra_68",
				data = playerPermanentStaticsDetail.TeamId
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_69",
				data = GetPlayerFirstBeDamage(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_96",
				data = GetWarmGameWay(world)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_97",
				data = GetPlayerStatisBDList(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_98",
				data = GetRoundResultList(gameStaticsDetailComp)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_99",
				data = GetPlayerTeamWinCount(world, playerPermanentStaticsDetail)
			});
			GameStateComponent singletonComponent4 = world.GetSingletonComponent<GameStateComponent>(createNew: false);
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_100",
				data = singletonComponent4.CurrentRound
			});
			data.Properties.Add(new TrackingPropertyData<uint>
			{
				paramName = "extra_101",
				data = singletonComponent4.CurrentRoundWinGroupID
			});
			BotHostingComponent singletonComponent5 = world.GetSingletonComponent<BotHostingComponent>(createNew: false);
			bool data5 = false;
			float time = 0f;
			if (singletonComponent5 != null)
			{
				data5 = singletonComponent5.GetTotalHostTime(playerEntity, out time);
			}
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_108",
				data = (data5 ? 1 : 0)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_109",
				data = time
			});
			var (data6, data7) = GetTeamDragonSituation(world, singletonComponent3, teamGroupId);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_110",
				data = data6
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_111",
				data = data7
			});
			data.Properties.Add(new TrackingPropertyData<List<int>>
			{
				paramName = "extra_112",
				data = GetPlayerUsePortalTime(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_113",
				data = GetPlayerHealingStat_113(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_114",
				data = GetPlayerHealedStat_114(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_115",
				data = GetPlayerInCombatTime(gameStaticsDetailComp, playerPermanentStaticsDetail)
			});
			string data8 = stringGetAllTeamRealPeer(world);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_116",
				data = data8
			});
			AFKComponent singletonComponent6 = world.GetSingletonComponent<AFKComponent>(createNew: false);
			if (singletonComponent6 != null)
			{
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_102",
					data = singletonComponent6.GetInactiveTimesLog(playerEntity.ID)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_103",
					data = (singletonComponent6.everWarned.Contains(playerEntity.ID) ? 1 : 0)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_104",
					data = (singletonComponent6.everKicked.Contains(playerEntity.ID) ? 1 : 0)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_105",
					data = (singletonComponent6.kickHost.Contains(playerEntity.ID) ? 1 : 0)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_106",
					data = (singletonComponent6.kickReconnect.Contains(playerEntity.ID) ? 1 : 0)
				});
				if (singletonComponent6.totalAfkTime.TryGetValue(playerEntity.ID, out var value))
				{
					data.Properties.Add(new TrackingPropertyData<float>
					{
						paramName = "extra_107",
						data = value
					});
				}
			}
			OccupyDataFill(world, data, gameStaticsDetailComp, playerPermanentStaticsDetail);
			PayloadDataFill(world, data, gameStaticsDetailComp, playerPermanentStaticsDetail);
			playerPermanentStaticsDetail.TrackingDataList.Add(data);
			return true;
		}
		case eTrackingEventType.bh_pvp_shopbuy:
			return false;
		case eTrackingEventType.bh_pvp_sellitem:
			return false;
		case eTrackingEventType.bh_pvp_shoprefresh:
			return false;
		case eTrackingEventType.bh_pvp_playerkill:
			return false;
		case eTrackingEventType.bh_pvp_playerassist:
			return false;
		case eTrackingEventType.bh_pvp_playerdie:
			return false;
		case eTrackingEventType.bh_pvp_playerresu:
			return false;
		case eTrackingEventType.bh_pvp_levelup:
			return false;
		case eTrackingEventType.bh_pvp_openchest:
			return false;
		default:
			return false;
		}
	}

	private static void SetPVPStartProperty(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, uint ownGroupId, uint enemyGroup)
	{
		List<string> list = CollectionPool<List<string>, string>.Get();
		List<string> list2 = CollectionPool<List<string>, string>.Get();
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in gameStaticsDetailComp.PlayerPermanentStaticsDetail)
		{
			bool flag = false;
			Entity entity = world.GetEntity(item.Key);
			if (entity != null && entity.HasTag(35))
			{
				flag = true;
			}
			uint playerId = item.Value.PlayerId;
			uint teamId = item.Value.TeamId;
			if (ownGroupId == teamId)
			{
				if (flag)
				{
					list.Add("0");
					num++;
				}
				else
				{
					list.Add(playerId.ToString());
				}
			}
			else if (enemyGroup == teamId)
			{
				if (flag)
				{
					list2.Add("0");
					num2++;
				}
				else
				{
					list2.Add(playerId.ToString());
				}
			}
		}
		TrackingPropertyData<List<string>> trackingPropertyData = new TrackingPropertyData<List<string>>();
		trackingPropertyData.paramName = "extra_7";
		trackingPropertyData.data = list;
		data.Properties.Add(trackingPropertyData);
		TrackingPropertyData<List<string>> trackingPropertyData2 = new TrackingPropertyData<List<string>>();
		trackingPropertyData2.paramName = "extra_8";
		trackingPropertyData2.data = list2;
		data.Properties.Add(trackingPropertyData2);
		TrackingPropertyData<int> trackingPropertyData3 = new TrackingPropertyData<int>();
		trackingPropertyData3.paramName = "extra_9";
		trackingPropertyData3.data = num;
		data.Properties.Add(trackingPropertyData3);
		TrackingPropertyData<int> trackingPropertyData4 = new TrackingPropertyData<int>();
		trackingPropertyData4.paramName = "extra_10";
		trackingPropertyData4.data = num2;
		data.Properties.Add(trackingPropertyData4);
	}

	private static void SetFrontCurrencyDataProperty(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, int frontCurrencyNum)
	{
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_17",
			data = frontCurrencyNum
		});
	}

	private static void SetPVPLiveDataProperty(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, PlayerPermanentStaticsDetail playerPermanentStaticsDetail, Entity playerEntity, Entity _otherEntity, int oldExp = 0, int newExp = 0, int afterCurrency = -1)
	{
		SetPVPLiveDataProperty_Com(world, gameStaticsDetailComp, data, playerPermanentStaticsDetail, playerEntity, _otherEntity, oldExp, newExp, afterCurrency);
		if (GameModeUtils.IsARAMMode(world))
		{
			SetPVPLiveDataProperty_ARAM(world, gameStaticsDetailComp, data, playerPermanentStaticsDetail, playerEntity, _otherEntity, oldExp, newExp, afterCurrency);
		}
		else if (GameModeUtils.IsPayloadMode(world))
		{
			SetPVPLiveDataProperty_Payload(world, gameStaticsDetailComp, data, playerPermanentStaticsDetail, playerEntity, _otherEntity, oldExp, newExp, afterCurrency);
		}
		else if (GameModeUtils.IsOccupyMode(world))
		{
			SetPVPLiveDataProperty_Occupy(world, gameStaticsDetailComp, data, playerPermanentStaticsDetail, playerEntity, _otherEntity, oldExp, newExp, afterCurrency);
		}
	}

	private static void SetPVPLiveDataProperty_ARAM(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, PlayerPermanentStaticsDetail playerPermanentStaticsDetail, Entity playerEntity, Entity otherEntity, int oldExp = 0, int newExp = 0, int afterCurrency = -1)
	{
		ARAMGameModeComponent singletonComponent = world.GetSingletonComponent<ARAMGameModeComponent>();
		uint num = playerPermanentStaticsDetail.GroupId % 10;
		int data2 = 0;
		int data3 = 0;
		int num2 = (int)(num - 1);
		for (int i = 0; i < singletonComponent.TeamTurretList.Count; i++)
		{
			if (num2 == i)
			{
				data2 = singletonComponent.TeamTurretList.get_Item(i).KillTurretCount;
			}
			else
			{
				data3 = singletonComponent.TeamTurretList.get_Item(i).KillTurretCount;
			}
		}
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_8",
			data = data2
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_9",
			data = data3
		});
	}

	private static void SetPVPLiveDataProperty_Com(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, PlayerPermanentStaticsDetail playerPermanentStaticsDetail, Entity playerEntity, Entity otherEntity, int oldExp = 0, int newExp = 0, int afterCurrency = -1)
	{
		world.GetSingletonComponent<ARAMGameModeComponent>();
		uint groupId = playerPermanentStaticsDetail.GroupId % 10;
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_7",
			data = GetEventPosition(world, playerEntity)
		});
		data.Properties.Add(new TrackingPropertyData<float>
		{
			paramName = "extra_10",
			data = GetRoundTimeNow(world, gameStaticsDetailComp)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_11",
			data = GetCurrentHpData(world, playerEntity)
		});
		if (oldExp > 0)
		{
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_12",
				data = GetTeamLevelInfo(world, oldExp)
			});
		}
		if (newExp > 0)
		{
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_13",
				data = GetTeamLevelInfo(world, newExp)
			});
		}
		else
		{
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_13",
				data = GetTeamLevelInfoByGroup(world, groupId)
			});
		}
		data.Properties.Add(new TrackingPropertyData<List<int>>
		{
			paramName = "extra_15",
			data = GetRoleNormalBDData(playerEntity)
		});
		data.Properties.Add(new TrackingPropertyData<List<int>>
		{
			paramName = "extra_16",
			data = GetRoleBDGrooveData(playerEntity)
		});
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_18",
			data = ((afterCurrency > 0) ? afterCurrency : BackPackUtils.GetItemNum(world, playerEntity.ID, singletonComponent.CurrencyID))
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_19",
			data = GetCurrentRoleBaseData(world, playerEntity, playerPermanentStaticsDetail)
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_40",
			data = GetCurrentRound(world)
		});
	}

	private static void SetPVPLiveDataProperty_Payload(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, PlayerPermanentStaticsDetail playerPermanentStaticsDetail, Entity playerEntity, Entity _otherEntity, int oldExp = 0, int newExp = 0, int afterCurrency = -1)
	{
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			uint teamId = playerPermanentStaticsDetail.TeamId;
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_31",
				data = singletonComponent.GetMoveDisCM(world, teamId)
			});
			CombatActor combatActor = PawnUtil.GetCombatActor(singletonComponent.GetPayloadEntity(world));
			string data2 = ((combatActor == null) ? string.Empty : $"{(int)combatActor.GetLogicPos().x}-{(int)combatActor.GetLogicPos().y}-{(int)combatActor.GetLogicPos().z}");
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_33",
				data = data2
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_36",
				data = ((singletonComponent.OwnedTeamGroupId == 999) ? 1 : 0)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_37",
				data = ((world.GetSingletonComponent<PayloadOverTimeComponent>().FirstTriggerTime > 0f) ? 1 : 0)
			});
			(int, int) inBoundaryNumBefore = GetInBoundaryNumBefore(world, singletonComponent, data.eventName, playerEntity, _otherEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_38",
				data = $"{inBoundaryNumBefore.Item1}-{inBoundaryNumBefore.Item2}"
			});
			(int, int) inBoundaryNumAfter = GetInBoundaryNumAfter(world, singletonComponent, data.eventName, playerEntity, _otherEntity);
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_39",
				data = $"{inBoundaryNumAfter.Item1}-{inBoundaryNumAfter.Item2}"
			});
		}
	}

	private static (int, int) GetInBoundaryNumBefore(World _world, PayloadGameModeComponent _payloadCom, string _eventName, Entity _playerEnity, Entity _otherEntity)
	{
		uint teamGroupId = TeamUtils.GetTeamGroupId(_world, _playerEnity);
		int item = ((teamGroupId == 1) ? _payloadCom.team1Num : _payloadCom.team2Num);
		int item2 = ((teamGroupId == 1) ? _payloadCom.team2Num : _payloadCom.team1Num);
		return (item, item2);
	}

	private static (int, int) GetInBoundaryNumAfter(World _world, PayloadGameModeComponent _payloadCom, string _eventName, Entity _playerEnity, Entity _otherEntity)
	{
		(int, int) inBoundaryNumBefore = GetInBoundaryNumBefore(_world, _payloadCom, _eventName, _playerEnity, _otherEntity);
		if (string.Equals(_eventName, "bh_pvp_playerkill"))
		{
			uint playerEntityIdByRole = GamePlayStaticUtils.GetPlayerEntityIdByRole(_world, _otherEntity);
			if (playerEntityIdByRole != 0 && _payloadCom.InBoundarySet.Contains(playerEntityIdByRole))
			{
				inBoundaryNumBefore.Item2--;
			}
		}
		else if (string.Equals(_eventName, "bh_pvp_playerdie") && _payloadCom.InBoundarySet.Contains(_playerEnity.ID))
		{
			inBoundaryNumBefore.Item1--;
		}
		return (inBoundaryNumBefore.Item1, inBoundaryNumBefore.Item2);
	}

	private static void SetPVPLiveDataProperty_Occupy(World world, GameStaticsDetailComponent gameStaticsDetailComp, TrackingData data, PlayerPermanentStaticsDetail playerPermanentStaticsDetail, Entity playerEntity, Entity _otherEntity, int oldExp = 0, int newExp = 0, int afterCurrency = -1)
	{
		OccupyGameModeComponent singletonComponent = world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			int teamId = (int)playerPermanentStaticsDetail.TeamId;
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_32",
				data = singletonComponent.GetTeamVictoryProgress(teamId) / (float)singletonComponent.GetVictoryMax()
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_34",
				data = ((singletonComponent.OwnedTeamGroupId == -1) ? 3 : ((singletonComponent.OwnedTeamGroupId == teamId) ? 1 : 2))
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_35",
				data = ((singletonComponent.OwnedTeamGroupId == -1) ? 3 : ((singletonComponent.OwnedTeamGroupId == teamId) ? 1 : 2))
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_36",
				data = ((singletonComponent.CurrentState == OccupyStateEnum.Contention) ? 1 : 0)
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_37",
				data = (singletonComponent.CheckInOverTime(world.CommandFrameTime) ? 1 : 0)
			});
		}
	}

	public static void TryMarkBHPvEFinish(World world, uint entityId)
	{
		if (LevelUtils.GetGameMode(world) == EGameMode.GM_PVE_POI)
		{
			GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
			string eventName = "bh_pve_finish";
			PlayerPermanentStaticsDetail playerPermanentStaticsDetail = singletonComponent.TryGetPlayerPermanentStaticsDetail(entityId);
			if (playerPermanentStaticsDetail != null)
			{
				TrackingData trackingData = new TrackingData();
				trackingData.eventName = eventName;
				trackingData.Properties = new List<ITrackingPropertyData>();
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_1",
					data = GetCurrentLevelBaseData(world)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_2",
					data = GetCurrentPlayerRoleBaseData(world, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<uint>
				{
					paramName = "extra_3",
					data = playerPermanentStaticsDetail.GroupId
				});
				bool data = LevelUtils.CheckInTowerBoss(world);
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_4",
					data = (data ? 1 : 0)
				});
				PVEGameFaceDataComponent singletonComponent2 = world.GetSingletonComponent<PVEGameFaceDataComponent>();
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_5",
					data = GetRoomStageCount(world)
				});
				int allMemberCount = singletonComponent2.AllMemberCount;
				int botCount = singletonComponent2.BotCount;
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_6",
					data = allMemberCount - botCount
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_7",
					data = botCount
				});
				trackingData.Properties.Add(new TrackingPropertyData<List<int>>
				{
					paramName = "extra_8",
					data = GetRoleNormalBDData(world, entityId, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<List<int>>
				{
					paramName = "extra_9",
					data = GetRoleBDGrooveData(world, entityId, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_10",
					data = GetBDTeamLevelData(world, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_11",
					data = GetEventPosition(playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_12",
					data = GetPlayerSettlementTypeExistType(world, entityId, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_13",
					data = DateTimeOffset.FromUnixTimeMilliseconds(singletonComponent.GameStartTime).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff")
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_14",
					data = (float)(DateTimeOffset.Now.ToUnixTimeMilliseconds() - singletonComponent.GameStartTime) / 1000f
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_15",
					data = playerPermanentStaticsDetail.CrossFrame * world.CurrentFrameCommandFrameInterval
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_16",
					data = playerPermanentStaticsDetail.PlayerQuitCount
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_17",
					data = ((playerPermanentStaticsDetail.PlayerQuitCount == 0) ? 1 : 0)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_18",
					data = GetPlayerQuantityOfAmmunitionConsumed(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_19",
					data = GetPlayerHitCount(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_20",
					data = GetPlayerWeaknessCount(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_21",
					data = GetPlayerAllDieCount(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_22",
					data = GetPlayerKillMonsterCountWithType(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_23",
					data = GetPlayerDamage2Monster(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_24",
					data = GetSelfDamageTakenAll(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_25",
					data = GetPlayerHealingGivenToOthers(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_26",
					data = GetPlayerSelfHealingReceived(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_27",
					data = GetPlayerUltraSkillTriggers(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_28",
					data = GetPlayerPassiveSkillTriggers(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_29",
					data = GetPlayerRoleTotalDistanceMoved(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_30",
					data = GetPlayerDamageDistance(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_31",
					data = GetBDDamage(world, entityId, singletonComponent)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_32",
					data = GetPlayerKillMonsterCountWithRoleAndType(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_33",
					data = GetRoleDamage2Monster(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_34",
					data = GetRoleBulletCreateStatics(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_35",
					data = GetRoleBulletTotalHitStatics(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_36",
					data = GetRoleBulletTotalWeaknessHitStatics(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_37",
					data = GetRoleBulletTotalDamageStatics(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_38",
					data = GetRoleBulletAverageDamageDistanceStatics(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, float>>
				{
					paramName = "extra_39",
					data = GetPlayerRoleSurvivalTime(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_40",
					data = GetPlayerUltraSkillTriggersEachRole(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_41",
					data = GetPlayerPassiveSkillTriggersEachRole(world, singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_42",
					data = GetPlayerRoleDistanceMoved(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<string, float>>
				{
					paramName = "extra_43",
					data = GetPlayerRoleUseTime(singletonComponent, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<int, int>>
				{
					paramName = "extra_44",
					data = GetRoleBuffData(world, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<Dictionary<int, int>>
				{
					paramName = "extra_45",
					data = GetBagData(world, playerPermanentStaticsDetail)
				});
				trackingData.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_46",
					data = GetPlayerSettlementScore(singletonComponent, playerPermanentStaticsDetail)
				});
				playerPermanentStaticsDetail.TrackingDataList.Add(trackingData);
			}
		}
	}

	public static bool AddPVE1201BaseTrackingEvent(World world, uint entityId, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComponent, ref TrackingData data)
	{
		if (world.GetSingletonComponent<GameFaceDataComponent>() == null)
		{
			return false;
		}
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(entityId);
		if (playerPermanentStaticsDetail == null)
		{
			return false;
		}
		SingletonPlayerStateComponent singletonComponent = world.GetSingletonComponent<SingletonPlayerStateComponent>();
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "server_time",
			data = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeOffset.Now.ToUnixTimeMilliseconds()).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff")
		});
		TrackingPropertyData<string> trackingPropertyData = new TrackingPropertyData<string>();
		trackingPropertyData.paramName = "extra_1";
		trackingPropertyData.data = GetCurrentLevelBaseData(world);
		data.Properties.Add(trackingPropertyData);
		TrackingPropertyData<string> trackingPropertyData2 = new TrackingPropertyData<string>();
		trackingPropertyData2.paramName = "extra_2";
		trackingPropertyData2.data = GetCurrentPlayerRoleBaseData(world, playerPermanentStaticsDetail);
		data.Properties.Add(trackingPropertyData2);
		TrackingPropertyData<int> trackingPropertyData3 = new TrackingPropertyData<int>();
		trackingPropertyData3.paramName = "extra_3";
		trackingPropertyData3.data = (int)world.GetSingletonComponent<NetworkBridge>().BattleId;
		data.Properties.Add(trackingPropertyData3);
		TrackingPropertyData<int> trackingPropertyData4 = new TrackingPropertyData<int>();
		trackingPropertyData4.paramName = "extra_4";
		trackingPropertyData4.data = singletonComponent._preCreatedRealPlayers.Count;
		data.Properties.Add(trackingPropertyData4);
		List<string> list = new List<string>();
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in gameStaticsDetailComponent.PlayerPermanentStaticsDetail)
		{
			bool flag = false;
			Entity entity = world.GetEntity(item.Key);
			if (entity != null && entity.HasTag(35))
			{
				flag = true;
			}
			uint playerId = item.Value.PlayerId;
			if (flag)
			{
				list.Add("0");
			}
			else
			{
				list.Add(playerId.ToString());
			}
		}
		TrackingPropertyData<List<string>> trackingPropertyData5 = new TrackingPropertyData<List<string>>();
		trackingPropertyData5.paramName = "extra_5";
		trackingPropertyData5.data = list;
		data.Properties.Add(trackingPropertyData5);
		TrackingPropertyData<int> trackingPropertyData6 = new TrackingPropertyData<int>();
		trackingPropertyData6.paramName = "extra_6";
		trackingPropertyData6.data = (int)((DateTimeOffset.Now.ToUnixTimeMilliseconds() - gameStaticsDetailComponent.GameStartTime) / 1000);
		data.Properties.Add(trackingPropertyData6);
		playerPermanentStaticsDetail.TrackingDataList.Add(data);
		return true;
	}

	private static bool AddPVE1201ActionExtraRoundTrackingEvent(World world, ref TrackingData data)
	{
		MonsterKillingRaceModeComponent singletonComponent = world.GetSingletonComponent<MonsterKillingRaceModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			TrackingPropertyData<int> trackingPropertyData = new TrackingPropertyData<int>();
			trackingPropertyData.paramName = "extra_13";
			trackingPropertyData.data = singletonComponent.CurrentRound;
			data.Properties.Add(trackingPropertyData);
			TrackingPropertyData<int> trackingPropertyData2 = new TrackingPropertyData<int>();
			trackingPropertyData2.paramName = "extra_14";
			trackingPropertyData2.data = ((singletonComponent.CurrentStage == MonsterKillStageEnum.Rest) ? 1 : 0);
			data.Properties.Add(trackingPropertyData2);
			return true;
		}
		return false;
	}

	public static bool AddPVE1201ActionExtraTrackingEvent(World world, uint entityId, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComponent, int frontCurrencyNum, int afterCurrencyNum, ref TrackingData data)
	{
		if (world.GetSingletonComponent<GameFaceDataComponent>() == null)
		{
			return false;
		}
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(entityId);
		if (playerPermanentStaticsDetail == null)
		{
			return false;
		}
		Entity entity = world.GetEntity(entityId);
		TrackingPropertyData<List<int>> trackingPropertyData = new TrackingPropertyData<List<int>>();
		trackingPropertyData.paramName = "extra_7";
		trackingPropertyData.data = GetRoleNormalBDData(world, entityId, playerPermanentStaticsDetail);
		data.Properties.Add(trackingPropertyData);
		TrackingPropertyData<List<int>> trackingPropertyData2 = new TrackingPropertyData<List<int>>();
		trackingPropertyData2.paramName = "extra_8";
		trackingPropertyData2.data = GetRoleBDGrooveData(entity);
		data.Properties.Add(trackingPropertyData2);
		TrackingPropertyData<string> trackingPropertyData3 = new TrackingPropertyData<string>();
		trackingPropertyData3.paramName = "extra_9";
		trackingPropertyData3.data = GetEventPosition(world, entity);
		data.Properties.Add(trackingPropertyData3);
		TrackingPropertyData<string> trackingPropertyData4 = new TrackingPropertyData<string>();
		trackingPropertyData4.paramName = "extra_10";
		trackingPropertyData4.data = GetCurrentHpData(world, entity);
		data.Properties.Add(trackingPropertyData4);
		TrackingPropertyData<int> trackingPropertyData5 = new TrackingPropertyData<int>();
		trackingPropertyData5.paramName = "extra_11";
		trackingPropertyData5.data = frontCurrencyNum;
		data.Properties.Add(trackingPropertyData5);
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>(createNew: false);
		TrackingPropertyData<int> trackingPropertyData6 = new TrackingPropertyData<int>();
		trackingPropertyData6.paramName = "extra_12";
		trackingPropertyData6.data = ((afterCurrencyNum > 0 || singletonComponent == null) ? afterCurrencyNum : BackPackUtils.GetItemNum(world, entity.ID, singletonComponent.CurrencyID));
		data.Properties.Add(trackingPropertyData6);
		return true;
	}

	public static bool AddTrackingPVE1201Event(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComponent, Entity playerEntity, Entity _otherEntity, ref TrackingData data, int frontCurrencyNum, int afterCurrency = -1, bool IsTrackBot = false)
	{
		bool flag = false;
		flag = AddPVE1201BaseTrackingEvent(world, playerEntity.ID, eventType, gameStaticsDetailComponent, ref data);
		if (!flag)
		{
			return flag;
		}
		if (eventType != eTrackingEventType.bh_pve_finish_1201)
		{
			flag = AddPVE1201ActionExtraTrackingEvent(world, playerEntity.ID, eventType, gameStaticsDetailComponent, frontCurrencyNum, afterCurrency, ref data);
			if (!flag)
			{
				return flag;
			}
			return AddPVE1201ActionExtraRoundTrackingEvent(world, ref data);
		}
		return flag;
	}

	public static void AddTrackingEvent_PVE1201ShopBuy(World world, GameStaticsDetailComponent gameStaticsDetailComponent, Entity playerEntity, int goodsId, InGameGoodsType goodsType, int goodsNum, ePurchaseType purchaseType, int frontCurrencyNum, int afterCurrencyNum = -1)
	{
		string eventName = "bh_pve_shopbuy_1201";
		if (gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(playerEntity.ID) == null)
		{
			return;
		}
		TrackingData data = new TrackingData();
		data.eventName = eventName;
		data.Properties = new List<ITrackingPropertyData>();
		if (!AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_shopbuy_1201, gameStaticsDetailComponent, playerEntity, null, ref data, frontCurrencyNum, afterCurrencyNum))
		{
			Log.Error("[TrackingUtils] bh_pve_shopbuy baseTrack fail");
			return;
		}
		if (goodsType == InGameGoodsType.Respawn)
		{
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_15",
				data = -1
			});
			return;
		}
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_15",
			data = (int)goodsType
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_16",
			data = goodsId
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_17",
			data = goodsNum
		});
		int data2 = 0;
		if ((purchaseType & ePurchaseType.AI) > ePurchaseType.Normal)
		{
			data2 = 2;
		}
		else if ((purchaseType & ePurchaseType.QuickBuy) > ePurchaseType.Normal)
		{
			data2 = 1;
		}
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_18",
			data = data2
		});
	}

	public static void AddTrackingEvent_PVE1201ShopSell(World world, GameStaticsDetailComponent gameStaticsDetailComponent, Entity playerEntity, int goodsId, int goodsType, int goodsNum, int frontCurrencyNum, int afterCurrencyNum = -1)
	{
		string eventName = "bh_pve_sellitem_1201";
		if (gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(playerEntity.ID) != null)
		{
			TrackingData data = new TrackingData();
			data.eventName = eventName;
			data.Properties = new List<ITrackingPropertyData>();
			if (!AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_sellitem_1201, gameStaticsDetailComponent, playerEntity, null, ref data, frontCurrencyNum, afterCurrencyNum))
			{
				Log.Error("[TrackingUtils] bh_pve_shopsell baseTrack fail");
				return;
			}
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_15",
				data = goodsType
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_16",
				data = goodsId
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_17",
				data = goodsNum
			});
		}
	}

	public static void AddTrackingEvent_PVE1201ShopRefresh(World world, GameStaticsDetailComponent gameStaticsDetailComponent, Entity playerEntity, bool isFree, int cost, int refreshTimes, int frontCurrencyNum)
	{
		string eventName = "bh_pve_shopfresh_1201";
		if (gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(playerEntity.ID) != null)
		{
			TrackingData data = new TrackingData();
			data.eventName = eventName;
			data.Properties = new List<ITrackingPropertyData>();
			if (!AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_shoprefresh_1201, gameStaticsDetailComponent, playerEntity, null, ref data, frontCurrencyNum, isFree ? frontCurrencyNum : (frontCurrencyNum - cost)))
			{
				Log.Error("[TrackingUtils] bh_pve_shoprefresh baseTrack fail");
				return;
			}
			data.Properties.Add(new TrackingPropertyData<bool>
			{
				paramName = "extra_15",
				data = isFree
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_16",
				data = cost
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_17",
				data = refreshTimes
			});
		}
	}

	public static void AddTrackingEvent_PVE1201PlayerDie(World world, GameStaticsDetailComponent gameStaticsDetailComponent, Entity deadPlayerEntity, Entity? killEntity, eDeadType deadType, int frontCurrencyNum)
	{
		string eventName = "bh_pve_playerdie_1201";
		if (gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(deadPlayerEntity.ID) != null)
		{
			TrackingData data = new TrackingData();
			data.eventName = eventName;
			data.Properties = new List<ITrackingPropertyData>();
			if (!AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_playerdie_1201, gameStaticsDetailComponent, deadPlayerEntity, null, ref data, frontCurrencyNum))
			{
				Log.Error("[TrackingUtils] bh_pve_playerdie baseTrack fail");
				return;
			}
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_15",
				data = GetKillerMonsterOrRoleReceiveDamageHistory(world, gameStaticsDetailComponent, deadPlayerEntity.ID, (int)(killEntity?.ID ?? 0))
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_16",
				data = GetAllMonsterRoleReceiveDamageHistory(world, gameStaticsDetailComponent, deadPlayerEntity.ID)
			});
		}
	}

	public static void AddTrackingEvent_PVE1201Resurrect(World world, GameStaticsDetailComponent gameStaticsDetailComponent, Entity playerEntity, bool isAutoRespawn, int frontCurrencyNum)
	{
		string eventName = "bh_pve_playerresu_1201";
		if (gameStaticsDetailComponent.TryGetPlayerPermanentStaticsDetail(playerEntity.ID) != null)
		{
			TrackingData data = new TrackingData();
			data.eventName = eventName;
			data.Properties = new List<ITrackingPropertyData>();
			if (!AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_playerresu_1201, gameStaticsDetailComponent, playerEntity, null, ref data, frontCurrencyNum))
			{
				Log.Error("[TrackingUtils] bh_pve_playerresu baseTrack fail");
				return;
			}
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_15",
				data = (isAutoRespawn ? 1 : 2)
			});
		}
	}

	public static void TryMarkBHPvE1201Finish(World world, uint entityId)
	{
		if (LevelUtils.GetGameMode(world) != EGameMode.GM_PVE_LITE)
		{
			return;
		}
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		string eventName = "bh_pve_finish_1201";
		PlayerPermanentStaticsDetail playerPermanentStaticsDetail = singletonComponent.TryGetPlayerPermanentStaticsDetail(entityId);
		if (playerPermanentStaticsDetail == null)
		{
			return;
		}
		TrackingData data = new TrackingData();
		data.eventName = eventName;
		data.Properties = new List<ITrackingPropertyData>();
		Entity entity = world.GetEntity(entityId);
		if (AddTrackingPVE1201Event(world, eTrackingEventType.bh_pve_finish_1201, singletonComponent, entity, null, ref data, 0, 0))
		{
			MonsterKillingRaceModeComponent singletonComponent2 = world.GetSingletonComponent<MonsterKillingRaceModeComponent>(createNew: false);
			if (singletonComponent2 != null)
			{
				GameStaticsDetailComponent singletonComponent3 = world.GetSingletonComponent<GameStaticsDetailComponent>();
				uint teamGroupId = TeamUtils.GetTeamGroupId(world, entity);
				data.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_6",
					data = GetRoundTimeNow(world, singletonComponent3)
				});
				data.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_7",
					data = singletonComponent2.CalcTotalUseBattleTime()
				});
				data.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_8",
					data = singletonComponent2.CalcTotalUseRestTime()
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, float>>
				{
					paramName = "extra_9",
					data = GetPlayerRoleSurvivalTime(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_10",
					data = GetMonsterKillRaceBattleTimeList(singletonComponent2)
				});
				data.Properties.Add(new TrackingPropertyData<List<int>>
				{
					paramName = "extra_11",
					data = singletonComponent2.MarkEarlyResetRound
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_12",
					data = GetPlayerSettlementTypeExistType(world, entityId, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_13",
					data = DateTimeOffset.FromUnixTimeMilliseconds(singletonComponent.GameStartTime).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff")
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_14",
					data = GetPlayerMonsterKDA(singletonComponent3, entity.ID)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_15",
					data = GetTeamKD(singletonComponent3, teamGroupId)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_16",
					data = GetRatingInfo(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_17",
					data = GetPlayerKillMonsterCountWithRoleAndType2(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_18",
					data = GetPlayerDamage2Monster2(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_19",
					data = GetSelfDamageTakenPve(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_20",
					data = singletonComponent.GetPlayerCoinObtainRecord(world, entity.ID)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_21",
					data = singletonComponent.GetPlayerCoinObtainWayInfo(world, entity.ID)
				});
				data.Properties.Add(new TrackingPropertyData<uint>
				{
					paramName = "extra_22",
					data = singletonComponent3.GetTeamCoinObtainTotal(world, teamGroupId)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_23",
					data = GetBattleResult(world, playerPermanentStaticsDetail)
				});
				bool flag = singletonComponent.WinGroupId == teamGroupId;
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_24",
					data = (playerPermanentStaticsDetail.Mvp ? (flag ? 1 : 2) : 0)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_25",
					data = GetPlayerQuantityOfAmmunitionConsumed(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_26",
					data = GetPlayerHitCount(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_27",
					data = GetPlayerWeaknessCount(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_28",
					data = GetPlayerHealingGivenToOthers(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_29",
					data = GetPlayerSelfHealingReceived(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_30",
					data = GetPlayerUltraSkillTriggers(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_31",
					data = GetPlayerPassiveSkillTriggers(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_32",
					data = GetPlayerRoleTotalDistanceMoved(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<float>
				{
					paramName = "extra_33",
					data = GetPlayerDamageDistance(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_34",
					data = GetPlayerSelfArmorRecovery(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<int>
				{
					paramName = "extra_35",
					data = GetPlayerDashCount(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_36",
					data = GetPlayerUltraSkillTriggersEachRole(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_37",
					data = GetPlayerPassiveSkillTriggersEachRole(world, singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_38",
					data = GetPlayerInteractSuccessNum(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_39",
					data = GetBDDamage(world, entity.ID, singletonComponent)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_40",
					data = GetRoleBulletCreateStatics(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_41",
					data = GetRoleBulletTotalHitStatics(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_42",
					data = GetRoleBulletTotalWeaknessHitStatics(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_43",
					data = GetRoleBulletTotalDamageStatics(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<string, string>>
				{
					paramName = "extra_44",
					data = GetRoleBulletAverageDamageDistanceStatics(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_45",
					data = GetPlayerRoleDistanceMoved(singletonComponent3, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<int, int>>
				{
					paramName = "extra_46",
					data = GetRoleBuffData(world, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<Dictionary<int, int>>
				{
					paramName = "extra_47",
					data = GetBagData(world, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_48",
					data = GetDamageAttackOnHealthPvp(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_49",
					data = GetDamageAttackOnArmorPvp(singletonComponent, playerPermanentStaticsDetail)
				});
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = "extra_50",
					data = GetMonsterBossAliveTime(world)
				});
			}
		}
	}

	private static string GetMonsterKillRaceBattleTimeList(MonsterKillingRaceModeComponent monsterKillingRaceModeComponent)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		foreach (float item in monsterKillingRaceModeComponent.BattleTime)
		{
			uint value = (uint)item;
			if (num != 1)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(num);
			stringBuilder.Append(":");
			stringBuilder.Append(value);
			num++;
		}
		return stringBuilder.ToString();
	}

	private static string GetMonsterBossAliveTime(World world)
	{
		string text = "";
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			Log.Error("怪物模块 LevelAIDataSubSystemImpl为空");
			return text;
		}
		if (moduleDataImpl.MonsterBossAliveEvent.Count == 0)
		{
			return text;
		}
		Dictionary<int, MonsterAliveRecordData> dictionary = new Dictionary<int, MonsterAliveRecordData>(moduleDataImpl.MonsterBossAliveEvent.Count);
		foreach (KeyValuePair<uint, MonsterGPInsInfo> item in moduleDataImpl.MonsterBossAliveEvent)
		{
			float num = 0f;
			if (item.Value.DeadTime > 0f)
			{
				num = item.Value.DeadTime - item.Value.SpawnTime;
				if (dictionary.TryGetValue(item.Value.MonsID, out var value))
				{
					value.TotalTime += num;
					value.Count++;
					dictionary[item.Value.MonsID] = value;
				}
				else
				{
					dictionary.Add(item.Value.MonsID, new MonsterAliveRecordData
					{
						TotalTime = num,
						Count = 1
					});
				}
			}
		}
		foreach (KeyValuePair<int, MonsterAliveRecordData> item2 in dictionary)
		{
			text += $"{item2.Key}:{item2.Value.TotalTime:F0}_{item2.Value.Count},";
		}
		return text;
	}

	public static bool AddTrakingEvent_NetWork(World world, eTrackingEventType eventType, GameStaticsDetailComponent gameStaticsDetailComp, Entity playerEntity, out TrackingData data)
	{
		return AddTrackingEvent(world, eventType, gameStaticsDetailComp, playerEntity, null, 0, 0, 0, IsTrackBot: true, out data);
	}

	public static void AddGlobalDataProperty_bh_pvp_server_info(World world, out TrackingData data)
	{
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		data = new TrackingData();
	}

	public static void AddCommonDataProperty_client_event_disconnect(World world, uint playerID, client_event_disconnect client_event_disconnect)
	{
	}

	private static void OccupyDataFill(World world, TrackingData data, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		EGameMode gameMode = LevelUtils.GetGameMode(world);
		if ((gameMode == EGameMode.GM_Occupy || gameMode == EGameMode.GM_OccupyMultiRound) && gameStaticsDetailComponent != null && world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false) != null)
		{
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_70",
				data = GetOccupyVictoryData(world, gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_72",
				data = gameStaticsDetailComponent.occupyOverTotalTime
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_73",
				data = GetOccupyFirstInAreaTime(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<float>
			{
				paramName = "extra_74",
				data = gameStaticsDetailComponent.occupyCompeteTotalTime
			});
			data.Properties.Add(new TrackingPropertyData<int>
			{
				paramName = "extra_75",
				data = gameStaticsDetailComponent.occupyCompeteTotalCount
			});
			data.Properties.Add(new TrackingPropertyData<List<int>>
			{
				paramName = "extra_80",
				data = GetOccupyCompeteStartInOverTime(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_84",
				data = GetOccupyCompeteKeyPointInfo(isStart: false, gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_85",
				data = GetOccupyCompeteCrossTime(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_86",
				data = GetOccupyCompeteOverAllInAreaData(world, gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_87",
				data = GetOccupyCompeteOverAllDeadInAreaData(world, gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_88",
				data = GetOccupyCompeteOverPlayerDeadCount(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_90",
				data = GetOccupyBelongChangeAllInAreaData(world, gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_91",
				data = GetOccupyBelongChangeBelongTeam(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_92",
				data = GetOccupyBelongChangeCrossCompeteTime(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_93",
				data = GetOccupyBelongChangeVictoryValue(gameStaticsDetailComponent, playerStaticsDetail)
			});
			data.Properties.Add(new TrackingPropertyData<string>
			{
				paramName = "extra_95",
				data = GetOccupyBelongChangePlayerInArea(gameStaticsDetailComponent, playerStaticsDetail)
			});
		}
	}

	private static string GetOccupyVictoryData(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		float num4 = 0f;
		OccupyGameModeComponent singletonComponent = world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		bool flag;
		if (playerStaticsDetail.TeamId == 1)
		{
			num2 = singletonComponent.TeamVictoryProgress1 / (float)singletonComponent.GetVictoryMax();
			flag = singletonComponent.OwnedTeamGroupId == 1;
			num = singletonComponent.TeamOccupyTime1;
		}
		else
		{
			num2 = singletonComponent.TeamVictoryProgress2 / (float)singletonComponent.GetVictoryMax();
			flag = singletonComponent.OwnedTeamGroupId == 2;
			num = singletonComponent.TeamOccupyTime2;
		}
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			num3 = value.takeOccupyOwnerCount;
			num4 = num;
		}
		return $"{num2}-{(flag ? 1 : 0)}-{num3}-{num4}";
	}

	private static float GetOccupyFirstInAreaTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		if (gameStaticsDetailComponent.OccupyPlayerStaticsDetails.TryGetValue(playerStaticsDetail.PlayerEntityId, out OccupyPlayerPermanentStaticsDetail value))
		{
			if (value.firstInAreaTime < 0f)
			{
				return -1f;
			}
			return value.firstInAreaTime;
		}
		return -1f;
	}

	private static string GetOccupyCompeteAreaPeopleCount(bool isStart, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (isStart == occupyCompeteData.isStart)
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}-{2}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.totalPeople, occupyCompeteData.realPeople);
				}
			}
		}
		return text;
	}

	private static string CheckOccupyCompeteStartPlayerInArea(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart)
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.playerMemberCount.ContainsKey(playerStaticsDetail.PlayerEntityId) ? 1 : 0);
				}
			}
		}
		return text;
	}

	private static string GetOccupyCompeteStartOccupyVictoryValue(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart)
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.victoryValue.ToString("F"));
				}
			}
		}
		return text;
	}

	private static List<int> GetOccupyCompeteStartInOverTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		List<int> list = new List<int>();
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart && occupyCompeteData.inOverTime)
				{
					list.Add((int)occupyCompeteData.time);
				}
			}
		}
		return list;
	}

	private static string GetOccupyCompeteKeyPointInfo(bool isStart, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		float num = -1f;
		int num2 = 0;
		int num3 = 0;
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (isStart == occupyCompeteData.isStart)
				{
					num = occupyCompeteData.time;
					num2 = occupyCompeteData.occupyBelong;
				}
				if (occupyCompeteData.isStart)
				{
					num3 = occupyCompeteData.competeBelong;
				}
				else if (!(num < 0f))
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}-{2}-{3}", num.ToString("F0"), (num2 != -1) ? ((num2 == playerStaticsDetail.TeamId) ? 1 : 2) : 0, (num3 != -1) ? ((num3 == playerStaticsDetail.TeamId) ? 1 : 2) : 0, (occupyCompeteData.competeBelong != -1) ? ((occupyCompeteData.competeBelong == playerStaticsDetail.TeamId) ? 1 : 2) : 0);
					num3 = -1;
				}
			}
		}
		return text;
	}

	private static string GetOccupyCompeteOverPlayerDeadCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (!occupyCompeteData.isStart)
				{
					if (text != "")
					{
						text += ",";
					}
					bool flag = occupyCompeteData.playerMemberCount.ContainsKey(playerStaticsDetail.PlayerEntityId);
					occupyCompeteData.playerDeadTotalCount.TryGetValue(playerStaticsDetail.PlayerEntityId, out var value2);
					text += string.Format("{0}:{1}-{2}", occupyCompeteData.time.ToString("F0"), flag ? 1 : 0, value2);
				}
			}
		}
		return text;
	}

	private static string GetOccupyCompeteIsInOverTime(bool isStart, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (isStart == occupyCompeteData.isStart)
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.inOverTime ? 1 : 0);
				}
			}
		}
		return text;
	}

	private static string GetOccupyCompeteCrossTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		float num = 0f;
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart)
				{
					num = occupyCompeteData.time;
				}
				else if (!(num < 0f))
				{
					if (text != "")
					{
						text += ",";
					}
					text += string.Format("{0}:{1}-{2}", occupyCompeteData.time.ToString("F0"), num.ToString("F0"), (occupyCompeteData.time - num).ToString("F0"));
				}
			}
		}
		return text;
	}

	private static string GetOccupyCompeteOverAllInAreaData(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart)
				{
					continue;
				}
				int num = 0;
				int num2 = 0;
				foreach (KeyValuePair<uint, int> item in occupyCompeteData.playerMemberCount)
				{
					num += item.Value;
					num2 += item.Value;
				}
				foreach (KeyValuePair<uint, int> item2 in occupyCompeteData.botMemberCount)
				{
					num2 += item2.Value;
				}
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}-{2}-{3}-{4}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.totalPeople, num2, occupyCompeteData.realPeople, num);
			}
		}
		return text;
	}

	private static string GetOccupyCompeteOverAllDeadInAreaData(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyCompeteData occupyCompeteData in value.OccupyCompeteDataList)
			{
				if (occupyCompeteData.isStart)
				{
					continue;
				}
				int num = 0;
				int num2 = 0;
				foreach (KeyValuePair<uint, int> item in occupyCompeteData.playerDeadTotalCount)
				{
					num += item.Value;
					num2 += item.Value;
				}
				foreach (KeyValuePair<uint, int> item2 in occupyCompeteData.botDeadTotalCount)
				{
					num2 += item2.Value;
				}
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}-{2}-{3}-{4}", occupyCompeteData.time.ToString("F0"), occupyCompeteData.playerDeadTotalCount.Count + occupyCompeteData.botDeadTotalCount.Count, num2, occupyCompeteData.playerDeadTotalCount.Count, num);
			}
		}
		return text;
	}

	private static string GetOccupyBelongChangeAllInAreaData(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyBelongChangeData occupyBelongChangeData in value.OccupyBelongChangeDataList)
			{
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}-{2}", occupyBelongChangeData.time.ToString("F0"), occupyBelongChangeData.totalPeople.Count + occupyBelongChangeData.totalBot.Count, occupyBelongChangeData.totalPeople.Count);
			}
		}
		return text;
	}

	private static string GetOccupyBelongChangeBelongTeam(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			int num = -1;
			foreach (IOccupyBelongChangeData occupyBelongChangeData in value.OccupyBelongChangeDataList)
			{
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}-{2}", occupyBelongChangeData.time.ToString("F0"), (num != -1) ? ((num == playerStaticsDetail.TeamId) ? 1 : 2) : 0, (occupyBelongChangeData.occupyBelong != -1) ? ((occupyBelongChangeData.occupyBelong == playerStaticsDetail.TeamId) ? 1 : 2) : 0);
				num = occupyBelongChangeData.occupyBelong;
			}
		}
		return text;
	}

	private static string GetOccupyBelongChangeCrossCompeteTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyBelongChangeData occupyBelongChangeData in value.OccupyBelongChangeDataList)
			{
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}-{2}", occupyBelongChangeData.time.ToString("F0"), occupyBelongChangeData.inOverTime ? 1 : 0, occupyBelongChangeData.competeTime.ToString("F0"));
			}
		}
		return text;
	}

	private static string GetOccupyBelongChangeVictoryValue(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyBelongChangeData occupyBelongChangeData in value.OccupyBelongChangeDataList)
			{
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}", occupyBelongChangeData.time.ToString("F0"), occupyBelongChangeData.victoryValue.ToString("F"));
			}
		}
		return text;
	}

	private static string GetOccupyBelongChangePlayerInArea(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		string text = "";
		if (gameStaticsDetailComponent.OccupyTeamStaticsDetails.TryGetValue(playerStaticsDetail.TeamId, out OccupyPermanentStaticsDetail value))
		{
			foreach (IOccupyBelongChangeData occupyBelongChangeData in value.OccupyBelongChangeDataList)
			{
				if (text != "")
				{
					text += ",";
				}
				text += string.Format("{0}:{1}", occupyBelongChangeData.time.ToString("F0"), occupyBelongChangeData.totalPeople.Contains(playerStaticsDetail.PlayerEntityId) ? 1 : 0);
			}
		}
		return text;
	}

	public static void PayloadDataFill(World world, TrackingData data, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail)
	{
		if (!GameModeUtils.IsPayloadMode(world) || gameStaticsDetailComponent == null)
		{
			return;
		}
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		PayloadOverTimeComponent singletonComponent2 = world.GetSingletonComponent<PayloadOverTimeComponent>(createNew: false);
		if (singletonComponent2 == null)
		{
			return;
		}
		uint teamId = playerStaticsDetail.TeamId;
		PayloadPermanentStaticsDetail teamDetail = gameStaticsDetailComponent.TryGetPayloadTeamStaticsDetail(teamId);
		PayloadPlayerPermanentStaticsDetail playerDetail = gameStaticsDetailComponent.TryGetPayloadPlayerStaticsDetail(playerStaticsDetail.PlayerEntityId);
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_71",
			data = GetPayloadVictoryData(world, gameStaticsDetailComponent, playerStaticsDetail, singletonComponent, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<float>
		{
			paramName = "extra_72",
			data = ((singletonComponent2.FirstTriggerTime > 0f) ? (world.CommandFrameTime - singletonComponent2.FirstTriggerTime) : 0f)
		});
		data.Properties.Add(new TrackingPropertyData<float>
		{
			paramName = "extra_73",
			data = GetPayloadFirstInAreaTime(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<float>
		{
			paramName = "extra_74",
			data = gameStaticsDetailComponent.occupyCompeteTotalTime
		});
		data.Properties.Add(new TrackingPropertyData<int>
		{
			paramName = "extra_75",
			data = GetCompeteCount(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_76",
			data = GetCompeteStartTeamNumData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_77",
			data = GetCompeteStartInBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_78",
			data = GetCompeteStartBotPosData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_79",
			data = GetCompeteStartMoveDisData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_81",
			data = GetCompeteStartBotOwnedData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_82",
			data = GetCompeteStartInOverTimeData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_83",
			data = GetCompeteEndTeamNumData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_84",
			data = GetCompeteEndBotOwnedData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_85",
			data = GetCompeteTimeData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_86",
			data = GetCompeteEnterBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_87",
			data = GetCompeteDeadInBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_88",
			data = GetCompetePlayerEnterAndDeadInBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_89",
			data = GetCompeteEndInOverTimeData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_90",
			data = GetOwnedChangeInBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_91",
			data = GetOwnedChangeRetData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_92",
			data = GetOwnedChangeInOverTimeData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
		List<string> ownedChangeMoveDisData = GetOwnedChangeMoveDisData(teamDetail);
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_93",
			data = ((ownedChangeMoveDisData.Count > 0) ? ownedChangeMoveDisData[0] : "")
		});
		if (ownedChangeMoveDisData.Count > 0)
		{
			for (int i = 1; i < ownedChangeMoveDisData.Count; i++)
			{
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = $"payload_push_dis_{i}",
					data = ownedChangeMoveDisData[i]
				});
			}
		}
		List<string> ownedChangeBotPosData = GetOwnedChangeBotPosData(teamDetail);
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_94",
			data = ((ownedChangeBotPosData.Count > 0) ? ownedChangeBotPosData[0] : "")
		});
		if (ownedChangeBotPosData.Count > 0)
		{
			for (int j = 1; j < ownedChangeBotPosData.Count; j++)
			{
				data.Properties.Add(new TrackingPropertyData<string>
				{
					paramName = $"payload_push_dis_{j}",
					data = ownedChangeBotPosData[j]
				});
			}
		}
		data.Properties.Add(new TrackingPropertyData<string>
		{
			paramName = "extra_95",
			data = GetOwnedChangePlayerInBoundaryData(gameStaticsDetailComponent, playerStaticsDetail, teamDetail, playerDetail)
		});
	}

	private static string GetPayloadVictoryData(World world, GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadGameModeComponent payloadCom, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		uint teamId = playerStaticsDetail.TeamId;
		int moveDisCM = payloadCom.GetMoveDisCM(world, teamId);
		int num = ((payloadCom.GetMoveDis(world, teamId) >= payloadCom.TargetMoveDis) ? 1 : 0);
		int num2 = 0;
		if (payloadCom.OwnedTeamGroupId == 1 || payloadCom.OwnedTeamGroupId == 2)
		{
			num2 = ((payloadCom.OwnedTeamGroupId == teamId) ? 1 : 2);
		}
		int totalOwnedCount = teamDetail.TotalOwnedCount;
		int num3 = (int)teamDetail.TotalOwnedTime;
		int num4 = (int)teamDetail.FirstCheckPointTime;
		int ownedCenterPointCount = teamDetail.OwnedCenterPointCount;
		int num5 = ((!(teamDetail.MoveDisWhenEnterOverTime < 0f)) ? ((int)((payloadCom.GetMoveDis(world, teamId) - teamDetail.MoveDisWhenEnterOverTime) * 100f)) : 0);
		return $"{moveDisCM}-{num}-{num2}-{totalOwnedCount}-{num3}-{num4}-{ownedCenterPointCount}-{num5}";
	}

	private static float GetPayloadFirstInAreaTime(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		if (playerDetail.firstInAreaTime < 0f)
		{
			return -1f;
		}
		return playerDetail.firstInAreaTime;
	}

	private static int GetCompeteCount(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		return teamDetail.PayloadCompeteData.Count;
	}

	private static string GetCompeteStartTeamNumData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{payloadCompeteData.StartInBoundaryPlayer.Count}-{payloadCompeteData.StartRealPlayerNum}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteEndTeamNumData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{payloadCompeteData.EndInBoundaryPlayer.Count}-{payloadCompeteData.EndRealPlayerNum}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteStartInBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{(payloadCompeteData.StartInBoundaryPlayer.Contains(playerDetail.PlayerEntityId) ? 1 : 0)}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteStartBotPosData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			float3 botPos = payloadCompeteData.BotPos;
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{(int)botPos.x}_{(int)botPos.y}_{(int)botPos.z}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteStartMoveDisData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{payloadCompeteData.MoveDisCM}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteStartBotOwnedData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			uint startOwnerTeam = payloadCompeteData.StartOwnerTeam;
			uint endOwnerTeam = payloadCompeteData.EndOwnerTeam;
			uint teamId = playerStaticsDetail.TeamId;
			startOwnerTeam = ((startOwnerTeam != 0 && 999 != startOwnerTeam) ? ((startOwnerTeam == teamId) ? 1u : 2u) : 0u);
			endOwnerTeam = ((endOwnerTeam != 0 && 999 != endOwnerTeam) ? ((endOwnerTeam == teamId) ? 1u : 2u) : 0u);
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{startOwnerTeam}-{startOwnerTeam}-{endOwnerTeam}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteEndBotOwnedData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			uint startOwnerTeam = payloadCompeteData.StartOwnerTeam;
			uint endOwnerTeam = payloadCompeteData.EndOwnerTeam;
			uint teamId = playerStaticsDetail.TeamId;
			startOwnerTeam = ((startOwnerTeam != 0 && 999 != startOwnerTeam) ? ((startOwnerTeam == teamId) ? 1u : 2u) : 0u);
			endOwnerTeam = ((endOwnerTeam != 0 && 999 != endOwnerTeam) ? ((endOwnerTeam == teamId) ? 1u : 2u) : 0u);
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{startOwnerTeam}-{startOwnerTeam}-{endOwnerTeam}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteStartInOverTimeData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.StartTimeFromOpen}:{payloadCompeteData.StartInOverTime}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteEndInOverTimeData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{payloadCompeteData.EndInOverTime}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteTimeData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{(int)payloadCompeteData.StartTimeFromOpen}-{(int)(payloadCompeteData.EndTimeFromOpen - payloadCompeteData.StartTimeFromOpen)}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteEnterBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{payloadCompeteData.EverEnterBoundaryPlayer.Count}-{payloadCompeteData.TotalEnterCount}-{payloadCompeteData.EverEnterBoundaryRealPlayer.Count}-{payloadCompeteData.TotalEnterCountRealPlayer}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompeteDeadInBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{payloadCompeteData.EverDeadInBoundaryPlayer.Count}-{payloadCompeteData.TotalDeadInBoundaryCount}-{payloadCompeteData.EverDeadInBoundaryRealPlayer.Count}-{payloadCompeteData.TotalDeadInBoundaryCountRealPlayer}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetCompetePlayerEnterAndDeadInBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadCompeteData.Count; i++)
		{
			PayloadCompeteData payloadCompeteData = teamDetail.PayloadCompeteData[i];
			text += $"{(int)payloadCompeteData.EndTimeFromOpen}:{(payloadCompeteData.EverEnterBoundaryPlayer.Contains(playerDetail.PlayerEntityId) ? 1 : 0)}-{playerDetail.DeadInBoundary}";
			if (i != teamDetail.PayloadCompeteData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetOwnedChangeInBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			text += $"{(int)payloadOwnedChangeData.time}:{payloadOwnedChangeData.InBoundaryPlayer.Count}-{payloadOwnedChangeData.InBoundaryRealPlayerNum}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetOwnedChangeRetData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		uint teamId = playerStaticsDetail.TeamId;
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			int num = 0;
			int num2 = 0;
			if (payloadOwnedChangeData.BeforeOwnedTeam == 1 || payloadOwnedChangeData.BeforeOwnedTeam == 2)
			{
				num = ((payloadOwnedChangeData.BeforeOwnedTeam == teamId) ? 1 : 2);
			}
			if (payloadOwnedChangeData.AfterOwnedTeam == 1 || payloadOwnedChangeData.AfterOwnedTeam == 2)
			{
				num2 = ((payloadOwnedChangeData.AfterOwnedTeam == teamId) ? 1 : 2);
			}
			text += $"{(int)payloadOwnedChangeData.time}:{num}-{num2}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static string GetOwnedChangeInOverTimeData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			text += $"{(int)payloadOwnedChangeData.time}:{payloadOwnedChangeData.InOverTime}-{0}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}

	private static List<string> GetOwnedChangeMoveDisData(PayloadPermanentStaticsDetail teamDetail)
	{
		List<string> list = new List<string>(4);
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			if (i == 50)
			{
				list.Add(text);
				text = "";
			}
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			text += $"{(int)payloadOwnedChangeData.time}:{payloadOwnedChangeData.MoveDis}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		list.Add(text);
		return list;
	}

	private static List<string> GetOwnedChangeBotPosData(PayloadPermanentStaticsDetail teamDetail)
	{
		List<string> list = new List<string>(8);
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			if (i == 50)
			{
				list.Add(text);
				text = "";
			}
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			float3 botPos = payloadOwnedChangeData.BotPos;
			text += $"{(int)payloadOwnedChangeData.time}:{(int)botPos.x}_{(int)botPos.y}_{(int)botPos.z}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		list.Add(text);
		return list;
	}

	private static string GetOwnedChangePlayerInBoundaryData(GameStaticsDetailComponent gameStaticsDetailComponent, PlayerPermanentStaticsDetail playerStaticsDetail, PayloadPermanentStaticsDetail teamDetail, PayloadPlayerPermanentStaticsDetail playerDetail)
	{
		string text = "";
		for (int i = 0; i < teamDetail.PayloadOwnedChangeData.Count; i++)
		{
			PayloadOwnedChangeData payloadOwnedChangeData = teamDetail.PayloadOwnedChangeData[i];
			text += $"{(int)payloadOwnedChangeData.time}:{(payloadOwnedChangeData.InBoundaryPlayer.Contains(playerDetail.PlayerEntityId) ? 1 : 0)}";
			if (i != teamDetail.PayloadOwnedChangeData.Count - 1)
			{
				text += ",";
			}
		}
		return text;
	}
}
