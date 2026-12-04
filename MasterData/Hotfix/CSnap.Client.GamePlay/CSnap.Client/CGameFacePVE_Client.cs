#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public class CGameFacePVE_Client : CGameFace_Client
{
	protected PVEGameFaceDataComponent _pvegameFaceComp;

	protected GameFaceDataComponent _commongameFaceComp;

	public CGameFacePVE_Client(World world, GameFaceParams faceParams)
		: base(world, GameFaceType.GameFacePVE_Client, faceParams)
	{
		_commongameFaceComp = world.GetSingletonComponent<GameFaceDataComponent>();
		_pvegameFaceComp = world.GetSingletonComponent<PVEGameFaceDataComponent>();
	}

	protected CGameFacePVE_Client(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
	}

	public override void InitListener_Client()
	{
		base.InitListener_Client();
		if (_pvegameFaceComp == null)
		{
			_pvegameFaceComp = _world.GetSingletonComponent<PVEGameFaceDataComponent>();
		}
		_pvegameFaceComp.OnRep_AllPlayerDeadTime.AddOnRepListener(OnAllPlayerDeadTimeChange);
		_pvegameFaceComp.OnRep_VoteRecord.AddOnRepListener(OnTowerBossVoteChanged);
		LevelMissionComponent singletonComponent = _world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.OnRep_LevelMissionNotifyDataList.AddOnRepListener(OnLevelMissionNotifyDataListChange);
			singletonComponent.OnRep_LevelMissionConditionNotifyDataList.AddOnRepListener(OnLevelMissionConditionNotifyDataListChange);
		}
		_world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false)?.OnRep_BindInfoList.AddOnRepListener(OnLevelUnitBindTotalChange);
	}

	public override void RemoveListener_Client()
	{
		base.RemoveListener_Client();
		_world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false)?.OnRep_BindInfoList.RemoveOnRepListener(OnLevelUnitBindTotalChange);
		LevelMissionComponent singletonComponent = _world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.OnRep_LevelMissionNotifyDataList.RemoveOnRepListener(OnLevelMissionNotifyDataListChange);
			singletonComponent.OnRep_LevelMissionConditionNotifyDataList.RemoveOnRepListener(OnLevelMissionConditionNotifyDataListChange);
		}
		if (_pvegameFaceComp == null)
		{
			_pvegameFaceComp = _world?.GetSingletonComponent<PVEGameFaceDataComponent>();
		}
		if (_pvegameFaceComp != null)
		{
			_pvegameFaceComp.OnRep_AllPlayerDeadTime.RemoveOnRepListener(OnAllPlayerDeadTimeChange);
			_pvegameFaceComp.OnRep_VoteRecord.RemoveOnRepListener(OnTowerBossVoteChanged);
		}
	}

	private void OnAllPlayerDeadTimeChange(float oldvalue, float newvalue)
	{
		AllDeadTimeChangeInfo arg = new AllDeadTimeChangeInfo
		{
			StartTime = newvalue
		};
		Signals.Get<AllDeadTimeChangeSignal>().Dispatch(arg);
	}

	private void OnTowerBossVoteChanged(VersionList<long> oldvalue, VersionList<long> newvalue)
	{
		Signals.Get<PoiTowerBossVoteChangeSignal>().Dispatch();
	}

	public override void OnInitialize_GameData(World world)
	{
		base.OnInitialize_GameData(world);
		InitializePOIGroupByMode();
	}

	private void InitializePOIGroupByMode()
	{
		PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>();
		singletonComponent.PoiIdList.Clear();
		singletonComponent.PoiExtendIdList.Clear();
		singletonComponent.Tower2Stages.Clear();
		singletonComponent.Tower2StagePOIs.Clear();
		int mapGroupId = LevelUtils.GetMapGroupId(_world);
		IPbConfigService service = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_POI) || LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			PVEPOIStageGroupConfig orDefault = service.GetTables().TbPVEPOIStageGroupConfig.GetOrDefault(mapGroupId);
			if (orDefault == null)
			{
				Log.Error($"[POI][GameResult][BossProgress]CGameFacePVE_Client InitializePOIGroupByMode Error!!! MapGroupId Error : {mapGroupId}");
				return;
			}
			List<int> list = new List<int>();
			int num = orDefault.StageGroupsPOI.Length;
			int num2 = -1;
			for (int i = 0; i < num; i++)
			{
				bool isTotalLastTower = i == num - 1;
				int[] array = orDefault.StageGroupsPOI[i];
				if (array.Length < 3)
				{
					Log.Error($"[Launch][GameResult][BossProgress]Init Poi Group Error!!! StageGroupsPOI Len smaller than 3!!! index: {i}");
					continue;
				}
				int num3 = array[0];
				int num4 = array[1];
				int num5 = array[2];
				if (num3 < 0 || num4 < 0 || num5 < 0)
				{
					Log.Error($"[Launch][GameResult][BossProgress]Init Poi Group Error!!! StageGroupsPOI <0, cannot as uint, index: {i}");
					continue;
				}
				if (!singletonComponent.Tower2StagePOIs.ContainsKey(num3))
				{
					list.Add(num3);
					singletonComponent.Tower2StagePOIs.Add(num3, new List<TowerPOIIDMS>());
					if (num2 != -1 && singletonComponent.Tower2StagePOIs.ContainsKey(num2))
					{
						List<TowerPOIIDMS> list2 = singletonComponent.Tower2StagePOIs.get_Item(num2);
						if (list2.Count > 0)
						{
							int index = list2.Count - 1;
							TowerPOIIDMS value = list2.get_Item(index);
							value.isSubLastTower = true;
							list2.set_Item(index, value);
						}
					}
				}
				TowerPOIIDMS item = new TowerPOIIDMS
				{
					IDMS = (uint)num4,
					ExtendModeID = (uint)num5,
					TowerID = num3,
					isSubLastTower = false,
					isTotalLastTower = isTotalLastTower,
					IndexOfTotalPoi = singletonComponent.PoiIdList.Count
				};
				singletonComponent.Tower2StagePOIs.get_Item(num3).Add(item);
				singletonComponent.PoiIdList.Add(num4);
				singletonComponent.PoiExtendIdList.Add(num5);
				num2 = num3;
			}
			int num6 = orDefault.StageLevelPOIProgress.Length;
			int num7 = orDefault.StageLevelPOIProgressRatio.Length;
			if (num6 < singletonComponent.Tower2StagePOIs.Count || num7 < singletonComponent.Tower2StagePOIs.Count || num6 != num7 || num6 == 0 || num7 == 0)
			{
				Log.Error($"[POI][BossProgress]:TbPVEPOIStageGroupConfig Stage层配置投放速率配置数量和层数不匹配，请检查 stageLevelPOIProgressLen:{num6},stageLevelPOIProgressRatioLen:{num7},投放组ID:{mapGroupId}");
				return;
			}
			for (int j = 0; j < list.Count; j++)
			{
				TowerStageConfig value2 = new TowerStageConfig
				{
					StagePOIProgress = orDefault.StageLevelPOIProgress[j],
					StagePOIProgressRatio = (float)orDefault.StageLevelPOIProgressRatio[j] * 0.001f,
					TowerID = list.get_Item(j)
				};
				int key = list.get_Item(j);
				singletonComponent.Tower2Stages.Add(key, value2);
			}
		}
		else
		{
			if (!LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_Tower))
			{
				return;
			}
			PVETowerStageGroupConfig orDefault2 = PbConfigManager.GetTables().TbPVETowerStageGroupConfig.GetOrDefault(mapGroupId);
			if (orDefault2 != null)
			{
				for (int k = 0; k < orDefault2.StageGroupsLobby.Length; k++)
				{
					int[] array2 = orDefault2.StageGroupsLobby[k];
					if (array2.Length < 2)
					{
						Log.Error($"[Launch][GameResult][POI]Init Poi Group Error!!! StageGroupsLobby Len smaller than 2!!! index: {k}");
						continue;
					}
					singletonComponent.PoiIdList.Add(array2[0]);
					singletonComponent.PoiExtendIdList.Add(array2[1]);
				}
				if (mapGroupId == 0)
				{
					Log.Error($"[POI]:TbPVETowerStageGroupConfig  投放组数据组 0为DS兜底测试数据，无第0层塔,投放组ID:{mapGroupId}");
				}
			}
			else
			{
				Log.Error($"[POI]:TbPVETowerStageGroupConfig  投放组数据查询失败,投放组ID:{mapGroupId}");
			}
		}
	}

	private void OnLevelMissionNotifyDataListChange(VersionList<LevelMissionNotifyData> oldvalue, VersionList<LevelMissionNotifyData> newvalue)
	{
		_world.GetSingletonComponent<LevelMissionComponent>().ClientDirty = true;
	}

	private void OnLevelMissionConditionNotifyDataListChange(VersionList<LevelMissionConditionNotifyData> oldvalue, VersionList<LevelMissionConditionNotifyData> newvalue)
	{
		_world.GetSingletonComponent<LevelMissionComponent>().ClientDirty = true;
	}

	private void OnLevelUnitBindTotalChange(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		_world.GetSingletonComponent<LevelUnitBindComponent>().FormatAllRendData<LevelUnitBindBranchData>(_world);
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new ClientAfterPOISwitchSystem());
		AddMatchPhaseSystem(new LocalRevengeTargetTagReactiveSystem());
		AddMatchPhaseSystem(new MatchPrepareSystem(), EGameMatchPhase.kMatchPhase1);
		AddMatchPhaseSystem(new ClientPVERoundPrepareSpawnSystem(), EGameMatchPhaseExtend.kMatchPhaseRoundPrepare);
		AddMatchPhaseSystem(new ClientStaticSpawnSystem(), EGameMatchPhaseExtend.kMatchPhasePrepare);
		AddMatchPhaseSystem(new ClientInGameScanSystem(), EGameMatchPhaseExtend.kMatchPhasePrepare);
		AddMatchPhaseSystem(new ClientLevelUnitBindSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		AddMatchPhaseSystem(new ClientDirectionGuideSystem());
		AddMatchPhaseSystem(new ClientAFKSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		if (gameMode == EGameMode.GM_PVE_LITE)
		{
			AddMatchPhaseSystem(new ClientProcessMonsterKillRaceModeBattleStageNotifyReliableSystem());
			AddMatchPhaseSystem(new ClientProcessMonsterKillRaceModeRestStageNotifyReliableSystem());
			AddMatchPhaseSystem(new ClientPVEMonsterKillRaceModeSystem(), EGameMatchPhaseExtend.kMatchRoundInProgress);
		}
		AddMatchPhaseSystem(new ClientPVEMatchEndSwitchControlSystem(), EGameMatchPhaseExtend.kMatchPhaseGameSettle);
	}
}
