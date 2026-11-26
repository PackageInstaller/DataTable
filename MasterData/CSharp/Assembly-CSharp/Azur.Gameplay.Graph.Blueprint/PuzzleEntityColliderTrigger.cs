using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("专用玩法 一笔画玩法", 0)]
[Category("WorldNodes/Functions/通用玩法")]
[Description("专用玩法 一笔画玩法")]
public class PuzzleEntityColliderTrigger : WorldFlowNode
{
	private struct PuzzleEffectConfig
	{
		public string rockMoveSmoke;

		public string rockSingleActive;

		public string rockSinglePermanent;

		public string rockSingleFinish;

		public string rockAllFinish;

		public string rockTransmitActive;

		public string rockTransmitPermanent;

		public string rockDoubleFirstPermanent;

		public string rockDoubleSecondPermanent;
	}

	private const float RESUME_RESTART_TRIGGER_BLOCK_INTERVAL = 0.05f;

	private const float MIN_ROCK_MOVE_TICK_INTERVAL = 0.02f;

	private const float ROCK_TOPOLOGY_NEIGHBOR_SPACING_RATIO = 1.7f;

	private const int MAX_ROCK_TOPOLOGY_NEIGHBOR_COUNT = 8;

	private static readonly Dictionary<EffectType, PuzzleEffectConfig> s_EffectConfigMap = new Dictionary<EffectType, PuzzleEffectConfig>
	{
		{
			EffectType.Type_Valley,
			new PuzzleEffectConfig
			{
				rockMoveSmoke = "pre_dragonbornruin_organ_04_active01",
				rockSingleActive = "pre_dragonbornruin_organ_04_active02",
				rockSinglePermanent = "pre_dragonbornruin_organ_04_loop",
				rockSingleFinish = "pre_dragonbornruin_organ_04_active04",
				rockAllFinish = "pre_dragonbornruin_organ_04_active03",
				rockTransmitActive = "pre_puzzle_trans_active",
				rockTransmitPermanent = "pre_puzzle_trans_idle",
				rockDoubleFirstPermanent = "pre_dragonbornruin_pedal_twice_01_loop",
				rockDoubleSecondPermanent = "pre_dragonbornruin_pedal_twice_02_loop"
			}
		},
		{
			EffectType.Type_Elf,
			new PuzzleEffectConfig
			{
				rockMoveSmoke = "pre_dragonbornruin_organ_04_active01",
				rockSingleActive = "pre_dragonbornruin_organ_04_active02",
				rockSinglePermanent = "pre_dragonbornruin_organ_04_loop",
				rockSingleFinish = "pre_dragonbornruin_organ_04_active04",
				rockAllFinish = "pre_dragonbornruin_organ_04_active03",
				rockTransmitActive = "pre_puzzle_trans_active",
				rockTransmitPermanent = "pre_puzzle_trans_idle",
				rockDoubleFirstPermanent = "pre_highelf_pedal_twice_01_loop",
				rockDoubleSecondPermanent = "pre_highelf_pedal_twice_02_loop"
			}
		},
		{
			EffectType.Type_ChinaTown,
			new PuzzleEffectConfig
			{
				rockMoveSmoke = "pre_dragonbornruin_organ_04_active01",
				rockSingleActive = "pre_dragonbornruin_organ_04_active02",
				rockSinglePermanent = "pre_dragonbornruin_organ_04_loop",
				rockSingleFinish = "pre_dragonbornruin_organ_04_active04",
				rockAllFinish = "pre_dragonbornruin_organ_04_active03",
				rockTransmitActive = "pre_puzzle_trans_active",
				rockTransmitPermanent = "pre_puzzle_trans_idle",
				rockDoubleFirstPermanent = "pre_puzzle_pedal_lihuazhoufield_01_loop",
				rockDoubleSecondPermanent = "pre_puzzle_pedal_lihuazhoufield_02_loop"
			}
		}
	};

	private Flow m_CurFlow;

	private FlowOutput m_InitEntryRock;

	private FlowOutput m_ActiveEntity;

	private FlowOutput m_PlayableReset;

	[Name("特效表现类型", 0)]
	[Description("区域特效：新芽山谷 / 高等精灵 / 镜花州")]
	public BBParameter<int> m_effectType_num;

	[Name("踩错石板震动音效", 0)]
	public BBParameter<string> m_MissStep;

	[Name("全体石块上升/下降移动距离(米)", 0)]
	public BBParameter<float> m_RockMoveDistance;

	[Name("单个石块下降移动距离(米)", 0)]
	public BBParameter<float> m_SingleRockMoveDistance;

	[Name("单个石块移动时间间隔内的移动距离", 0)]
	public BBParameter<float> m_SingleRockMoveIntervalToDistance;

	[Name("石块上升下降的移动时间间隔", 0)]
	public BBParameter<float> m_RockMoveTimerInterval;

	[Name("玩法完成后其他石块的下沉延迟时间", 0)]
	public BBParameter<float> m_CompletedDownTime;

	[Name("石块下沉后延迟隐藏的时间", 0)]
	public BBParameter<float> m_HideRockTime;

	[Name("触发传送石块角色延迟传送时间", 0)]
	public BBParameter<float> m_DelayTransmitTime;

	[Name("当前激活数量数量", 0)]
	public BBParameter<int> m_CurActiveCount;

	[Name("石块总数量", 0)]
	public BBParameter<int> m_CurRockTotalCount;

	[Name("提示飘字Key", 0)]
	public BBParameter<string> m_TipContentKey;

	[Name("单个石块直径大小", 0)]
	public BBParameter<float> m_RockSize;

	[Name("入口石块Entity", 0)]
	public BBParameter<EntityHandle> m_EntryRockEntity;

	[Name("是否显示入口石块的HUD", 0)]
	public BBParameter<bool> m_IsShowEntryRockHud;

	private bool m_PauseBlockReTriggerReset;

	private bool m_IsStartPlay;

	private bool m_IsPlayableFinish;

	private bool m_IsInitRockData;

	private bool m_RockTriggerState = true;

	private bool m_IsHideEntryRock;

	private Dictionary<int, PuzzleRockData> m_PuzzleRockDataDict = new Dictionary<int, PuzzleRockData>();

	private Dictionary<int, EntityHandle> m_AllPermanentEffect = new Dictionary<int, EntityHandle>();

	private List<EntityHandle> m_RemainingRockEntityList = new List<EntityHandle>();

	private List<int> m_StayTriggeredRockEntityIdList = new List<int>();

	private Dictionary<int, Action<ICollisionProbe>> m_RangeStayHandlerByRockEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private Dictionary<int, Action<ICollisionProbe>> m_RangeExitHandlerByRockEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private Dictionary<int, Action<ICollisionProbe>> m_RangeEnterHandlerByRockEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private int m_LastActiveRockEntityId;

	private int m_TransmitDestEntityId;

	private int m_RemainingRockMoveTimerId = -1;

	private float m_RemainingRockMoveDeltaY;

	private Dictionary<EntityHandle, Vector3> m_RemainingRockMoveStartPosMap;

	private int m_CompletedDownTimerId = -1;

	private int m_HideRockTimerId = -1;

	private long m_PlayOtherRockEffectCoroutineId = -1L;

	private List<int> m_SingleRockMoveTimerIds = new List<int>();

	private EffectType m_EffectType;

	private PuzzleEffectConfig GetEffectConfig()
	{
		if (!s_EffectConfigMap.TryGetValue(m_EffectType, out var value))
		{
			return s_EffectConfigMap.get_Item(EffectType.Type_Valley);
		}
		return value;
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("主动触发玩法重置", OnTriggerResetPlayable);
		AddFlowInput("触发玩法完成时特效", OnTriggerPlayableCompletedEffect);
		AddFlowInput("隐藏入口石块", OnHideEntryRock);
		m_ActiveEntity = AddFlowOutput("激活单个对象");
		m_PlayableReset = AddFlowOutput("玩法重置");
		m_InitEntryRock = AddFlowOutput("初始化入口石块");
		m_CurActiveCount.value = 0;
	}

	private void OnFlowInput(Flow f)
	{
		m_CurFlow = f;
		m_EffectType = (EffectType)m_effectType_num.value;
		InitRockEntityObjInfo();
	}

	private void InitRockEntityObjInfo()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		List<PlayableObject> list = playableUnit.FindAllPlayableObject();
		m_PuzzleRockDataDict.Clear();
		m_RemainingRockEntityList.Clear();
		m_StayTriggeredRockEntityIdList.Clear();
		m_LastActiveRockEntityId = 0;
		foreach (PlayableObject item in list)
		{
			if (item != null && !(item.tag == "") && !(item.tag == "chest") && !(item.tag == "effect") && !(item.tag == "totem"))
			{
				item.OnEntityCreated -= OnEntityCreated;
				item.OnEntityCreated += OnEntityCreated;
				if (m_PuzzleRockDataDict.Count <= list.Count - 2)
				{
					OnEntityCreated(item);
				}
			}
		}
	}

	private void OnEntityCreated(PlayableObject playableObj)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		int count = playableUnit.FindAllPlayableObject().Count;
		WorldEntity worldEntity = playableObj.entity;
		if (worldEntity == null)
		{
			return;
		}
		PuzzleRockType rockType = PuzzleRockType.CommonActive;
		if (playableObj.tag.Contains("transmit"))
		{
			rockType = PuzzleRockType.TransmitActive;
		}
		else
		{
			string text = playableObj.tag;
			if (!(text == "double"))
			{
				if (text == "entry")
				{
					rockType = PuzzleRockType.EntryActive;
				}
			}
			else
			{
				rockType = PuzzleRockType.DoubleActive;
			}
		}
		int id = playableObj.id;
		if (!m_PuzzleRockDataDict.TryGetValue(id, out var value))
		{
			value = new PuzzleRockData();
			m_PuzzleRockDataDict.set_Item(id, value);
		}
		int entityId = value.entityId;
		value.playableId = id;
		value.entityId = worldEntity.data.entityId;
		if (entityId != 0 && entityId != value.entityId)
		{
			foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
			{
				if (item.Value.neighborEntityIds.Remove(entityId))
				{
					item.Value.neighborEntityIds.Add(value.entityId);
				}
			}
		}
		value.tag = playableObj.tag;
		value.rockType = rockType;
		value.originPos = worldEntity.transform.position;
		if (!m_IsStartPlay && !m_IsPlayableFinish && (!value.IsEntryRock() || m_IsHideEntryRock))
		{
			SinkRockTo(value, worldEntity, m_RockMoveDistance.value);
			AzurWorld.visbleMgr.SetEntityVisible(show: false, worldEntity.data.entityId, EEntityHideSource.BluePrintCommon_1);
		}
		if (m_PuzzleRockDataDict.Count != count - 2)
		{
			return;
		}
		m_RemainingRockEntityList.Clear();
		foreach (KeyValuePair<int, PuzzleRockData> item2 in m_PuzzleRockDataDict)
		{
			EntityHandle entityHandle = GetEntityHandle(item2.Value);
			if (!item2.Value.IsEntryRock())
			{
				if (entityHandle != null)
				{
					m_RemainingRockEntityList.Add(entityHandle);
				}
			}
			else
			{
				m_EntryRockEntity.value = entityHandle;
			}
		}
		if (!m_IsInitRockData)
		{
			bool flag = StoreManager.GetStore<PlayableStore>().CheckIsFinish((uint)playableUnit.id);
			m_IsShowEntryRockHud.value = !flag && !m_IsHideEntryRock;
			m_IsPlayableFinish = flag;
			if (!flag)
			{
				BuildRockTopology();
				StartMoveRemainingRocks(-1f);
				foreach (KeyValuePair<int, PuzzleRockData> item3 in m_PuzzleRockDataDict)
				{
					value = item3.Value;
					Entity entity = GetEntityHandle(value)?.entity;
					if (entity != null)
					{
						value.dowmPos = entity.transform.position;
					}
				}
				if (m_IsHideEntryRock)
				{
					ColliderListenerHandler(isEntry: true, isRemove: true);
				}
				else
				{
					ColliderListenerHandler(isEntry: true, isRemove: false);
					m_InitEntryRock.Call(m_CurFlow);
				}
			}
			else
			{
				StartMoveRemainingRocks(-1f);
			}
			m_IsInitRockData = true;
		}
		else
		{
			RestoreRockOnEntityRecreated(value);
		}
	}

	private void RestoreRockOnEntityRecreated(PuzzleRockData rockData)
	{
		EntityHandle entityHandle = GetEntityHandle(rockData);
		Entity entity = entityHandle?.entity;
		if (entity == null)
		{
			return;
		}
		if (m_IsPlayableFinish)
		{
			SinkRockTo(rockData, entity, m_RockMoveDistance.value);
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
			return;
		}
		if (!m_IsStartPlay)
		{
			if (rockData.IsEntryRock())
			{
				if (m_IsHideEntryRock)
				{
					SinkRockTo(rockData, entity, m_RockMoveDistance.value);
					AzurWorld.visbleMgr.SetEntityVisible(show: false, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
				}
				else
				{
					ColliderListenerHandler(isEntry: true, isRemove: false);
				}
			}
			else
			{
				SinkRockTo(rockData, entity, m_RockMoveDistance.value);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
			}
			return;
		}
		ColliderListenerHandler(isEntry: true, isRemove: false);
		ColliderListenerHandler(isEntry: false, isRemove: false);
		PuzzleEffectConfig effectConfig = GetEffectConfig();
		if (rockData.IsTransmitRock())
		{
			AddSingelRockPermanentEffect(effectConfig.rockTransmitPermanent, entityHandle);
			if (rockData.triggerOnce >= 1)
			{
				SinkRockTo(rockData, entity, m_SingleRockMoveDistance.value);
			}
		}
		else if (rockData.IsDoubleRock())
		{
			if (rockData.triggerOnce >= 2)
			{
				SinkRockTo(rockData, entity, m_SingleRockMoveDistance.value);
				AddSingelRockPermanentEffect(effectConfig.rockDoubleSecondPermanent, entityHandle);
			}
			else if (rockData.triggerOnce == 1)
			{
				AddSingelRockPermanentEffect(effectConfig.rockDoubleFirstPermanent, entityHandle);
			}
		}
		else if (rockData.triggerOnce >= 1)
		{
			if (!rockData.IsEntryRock())
			{
				SinkRockTo(rockData, entity, m_SingleRockMoveDistance.value);
			}
			AddSingelRockPermanentEffect(effectConfig.rockSinglePermanent, entityHandle);
		}
	}

	private void SinkRockTo(PuzzleRockData rockData, Entity ent, float moveDistance)
	{
		Vector3 originPos = rockData.originPos;
		originPos.y -= Mathf.Max(0f, moveDistance);
		ent.transform.position = originPos;
	}

	private void BuildRockTopology()
	{
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			item.Value.neighborEntityIds?.Clear();
		}
		List<PuzzleRockData> list = new List<PuzzleRockData>(m_PuzzleRockDataDict.Count);
		List<PuzzleRockData> list2 = new List<PuzzleRockData>();
		Dictionary<PuzzleRockData, Vector3> dictionary = new Dictionary<PuzzleRockData, Vector3>(m_PuzzleRockDataDict.Count);
		foreach (KeyValuePair<int, PuzzleRockData> item2 in m_PuzzleRockDataDict)
		{
			PuzzleRockData value = item2.Value;
			list.Add(value);
			if (value.IsTransmitRock())
			{
				list2.Add(value);
			}
			Entity entity = GetEntityHandle(value)?.entity;
			if (entity != null)
			{
				dictionary.set_Item(value, entity.transform.localPosition);
			}
		}
		float num = EstimateGridSpacing(dictionary) * 1.7f;
		float num2 = num * num;
		for (int i = 0; i < list2.Count; i++)
		{
			PuzzleRockData puzzleRockData = list2.get_Item(i);
			if (puzzleRockData.HasTransmitBind())
			{
				continue;
			}
			for (int j = i + 1; j < list2.Count; j++)
			{
				PuzzleRockData puzzleRockData2 = list2.get_Item(j);
				if (puzzleRockData.tag.Equals(puzzleRockData2.tag))
				{
					puzzleRockData.transmitBindPlayableId = puzzleRockData2.playableId;
					puzzleRockData2.transmitBindPlayableId = puzzleRockData.playableId;
					break;
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			PuzzleRockData puzzleRockData3 = list.get_Item(k);
			if (!dictionary.TryGetValue(puzzleRockData3, out var value2))
			{
				continue;
			}
			for (int l = k + 1; l < list.Count; l++)
			{
				PuzzleRockData puzzleRockData4 = list.get_Item(l);
				if (dictionary.TryGetValue(puzzleRockData4, out var value3))
				{
					float num3 = Mathf.Abs(value2.x - value3.x);
					float num4 = Mathf.Abs(value2.z - value3.z);
					float num5 = num3 * num3 + num4 * num4;
					if (num5 <= num2)
					{
						puzzleRockData3.neighborEntityIds.Add(puzzleRockData4.entityId);
						puzzleRockData4.neighborEntityIds.Add(puzzleRockData3.entityId);
						Mathf.Sqrt(num5);
					}
				}
			}
			_ = puzzleRockData3.neighborEntityIds.Count;
			_ = 8;
		}
		m_CurRockTotalCount.value = m_PuzzleRockDataDict.Count - list2.Count;
	}

	private float EstimateGridSpacing(Dictionary<PuzzleRockData, Vector3> rockPosMap)
	{
		if (rockPosMap.Count < 2)
		{
			return Mathf.Max(0.01f, m_RockSize.value);
		}
		List<Vector3> list = new List<Vector3>(rockPosMap.Values);
		List<float> list2 = new List<float>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			float num = float.MaxValue;
			for (int j = 0; j < list.Count; j++)
			{
				if (i != j)
				{
					float num2 = list.get_Item(i).x - list.get_Item(j).x;
					float num3 = list.get_Item(i).z - list.get_Item(j).z;
					float num4 = num2 * num2 + num3 * num3;
					if (num4 < num)
					{
						num = num4;
					}
				}
			}
			if (num < float.MaxValue)
			{
				list2.Add(Mathf.Sqrt(num));
			}
		}
		if (list2.Count == 0)
		{
			return Mathf.Max(0.01f, m_RockSize.value);
		}
		list2.Sort();
		return Mathf.Max(0.01f, list2.get_Item(list2.Count / 2));
	}

	protected override void OnStop()
	{
		m_IsPlayableFinish = false;
		m_IsInitRockData = false;
		m_IsStartPlay = false;
		m_TransmitDestEntityId = 0;
		m_IsHideEntryRock = false;
		m_StayTriggeredRockEntityIdList.Clear();
		EnsurePlayerVisible();
		UnregisterOnPauseCallback();
		UnregisterSwitchHeroCallback();
		UnregisterOnEnterBattleCallback();
		RemoveAllRockColliderListener();
		StopOtherRockEffectCoroutine();
		StopHideRock();
		StopCompletedDown();
		StopSingleRockMove();
		StopRemainingRocksMove();
		RemoveAllPermanentEffect();
	}

	private void TryTriggerActiveRock(PuzzleRockData rockData)
	{
		if (BattleRelationUtil.IsInBattle(EntityManager.ControllingHeroEntity) || m_PauseBlockReTriggerReset || CheckIsTriggerResetRule(rockData))
		{
			return;
		}
		m_LastActiveRockEntityId = rockData.entityId;
		rockData.triggerOnce++;
		EntityHandle entityHandle = GetEntityHandle(rockData);
		if (rockData.IsEntryRock())
		{
			TriggerEntryActive(rockData);
		}
		else
		{
			if (rockData.IsTransmitRock())
			{
				if (rockData.triggerOnce <= 1)
				{
					StartMoveSingleRockDown(entityHandle, rockData);
				}
				else
				{
					PlayDownRockEffect(entityHandle, rockData);
				}
				TriggerTransmitActive(rockData);
				return;
			}
			if (rockData.IsDoubleRock())
			{
				TriggerDoubleActive(rockData);
				if (rockData.triggerOnce < 2)
				{
					return;
				}
			}
			else if (rockData.IsCommonRock())
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_Solving");
				StartMoveSingleRockDown(entityHandle, rockData);
			}
		}
		if (CheckPlayableCompleteState())
		{
			m_IsPlayableFinish = true;
			UnregisterOnEnterBattleCallback();
		}
		m_CurActiveCount.value++;
		m_ActiveEntity.Call(m_CurFlow);
	}

	private void SetIsShowEntryRock(bool isShow)
	{
		ColliderListenerHandler(isEntry: true, !isShow);
		AzurWorld.visbleMgr.SetEntityVisible(isShow, m_EntryRockEntity.value.entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
	}

	private void TriggerEntryActive(PuzzleRockData rockData)
	{
		m_IsStartPlay = true;
		m_PauseBlockReTriggerReset = false;
		RegisterOnPauseCallback();
		RegisterSwitchHeroCallback();
		RegisterOnEnterBattleCallback();
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_Start");
		PlayDownRockEffect(GetEntityHandle(rockData), rockData);
		StartMoveRemainingRocks(1f);
		ColliderListenerHandler(isEntry: false, isRemove: false);
		ShowAllDefaultPermanentEffect();
	}

	private void TriggerTransmitActive(PuzzleRockData rockData)
	{
		EntityHandle entityHandle = GetEntityHandle(rockData);
		RemoveSingleRockPermanentEffect(entityHandle);
		PlaySingleRockEffect(GetEffectConfig().rockTransmitActive, entityHandle, 1f);
		int restoreEntityId = rockData.entityId;
		TimerMgr.instance.Once((float _) =>
		{
			if (m_IsStartPlay && !m_IsPlayableFinish)
			{
				EntityHandle entityHandle2 = ((restoreEntityId > 0) ? EntityManager.GetEntity(restoreEntityId) : null);
				if (entityHandle2 != null && entityHandle2.IsValid())
				{
					AddSingelRockPermanentEffect(GetEffectConfig().rockTransmitPermanent, entityHandle2);
				}
			}
		}, 1f);
		if (m_TransmitDestEntityId != 0 && rockData.entityId == m_TransmitDestEntityId)
		{
			return;
		}
		PuzzleRockData rockDataByPlayableId = GetRockDataByPlayableId(rockData.transmitBindPlayableId);
		if (rockDataByPlayableId == null || GetEntityHandle(rockDataByPlayableId)?.entity == null)
		{
			return;
		}
		m_TransmitDestEntityId = rockDataByPlayableId.entityId;
		int playerEntityId = EntityManager.ControllingEntity.entity.data.entityId;
		Vector3 targetPos = rockDataByPlayableId.originPos;
		targetPos.y += 0.04f;
		TimerMgr.instance.Once((float _) =>
		{
			if (m_IsStartPlay && !m_IsPlayableFinish)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(playerEntityId);
				if (entityHandle2 != null && entityHandle2.IsValid())
				{
					AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_Teleport");
					entityHandle2.entity.data.SetPosition(targetPos);
				}
			}
		}, m_DelayTransmitTime.value);
	}

	private void TriggerDoubleActive(PuzzleRockData rockData)
	{
		EntityHandle entityHandle = GetEntityHandle(rockData);
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_Solving");
		if (rockData.triggerOnce == 1)
		{
			if (!string.IsNullOrEmpty(GetEffectConfig().rockDoubleFirstPermanent))
			{
				AddSingelRockPermanentEffect(GetEffectConfig().rockDoubleFirstPermanent, entityHandle);
			}
		}
		else if (rockData.triggerOnce >= 2)
		{
			RemoveSingleRockPermanentEffect(entityHandle);
			StartMoveSingleRockDown(entityHandle, rockData);
		}
	}

	private bool CheckIsTriggerResetRule(PuzzleRockData rockData)
	{
		if (!m_IsStartPlay)
		{
			return false;
		}
		if (rockData.IsTransmitRock())
		{
			return false;
		}
		if (rockData.IsActiveRock())
		{
			ResetPlayable();
			return true;
		}
		if (m_LastActiveRockEntityId != 0)
		{
			PuzzleRockData rockDataByRockEntityId = GetRockDataByRockEntityId(m_LastActiveRockEntityId);
			if (rockDataByRockEntityId != null && !rockDataByRockEntityId.IsNeighborRock(rockData.entityId))
			{
				ResetPlayable();
				return true;
			}
		}
		return false;
	}

	private void OnTriggerResetPlayable(Flow f)
	{
		m_CurFlow = f;
		ResetPlayable();
	}

	private void OnHideEntryRock(Flow f)
	{
		m_CurFlow = f;
		m_IsHideEntryRock = true;
		Entity entity = m_EntryRockEntity.value?.entity;
		if (entity != null)
		{
			PuzzleRockData rockDataByRockEntityId = GetRockDataByRockEntityId(entity.data.entityId);
			SinkRockTo(rockDataByRockEntityId, entity, m_RockMoveDistance.value);
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
			ColliderListenerHandler(isEntry: true, isRemove: true);
		}
	}

	private void OnTriggerPlayableCompletedEffect(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			RemoveAllPermanentEffect();
			PlayableObject playableObject2 = playableUnit.FindFirstPlayableObjectWithTag("effect");
			if (playableObject2 != null && playableObject2.entityHandle != null)
			{
				PlaySingleRockEffect(GetEffectConfig().rockAllFinish, playableObject2.entityHandle, 2f);
			}
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_Solved");
			PlayOtherRockEffect(GetEffectConfig().rockSingleFinish);
			StopCompletedDown();
			m_CompletedDownTimerId = TimerMgr.instance.Once((float dt) =>
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_End");
				StartMoveRemainingRocks(-1f);
			}, m_CompletedDownTime.value);
		}
	}

	private void ResetPlayable()
	{
		if (!m_IsPlayableFinish)
		{
			m_IsStartPlay = false;
			m_RockTriggerState = false;
			m_PauseBlockReTriggerReset = false;
			m_LastActiveRockEntityId = 0;
			m_TransmitDestEntityId = 0;
			m_IsHideEntryRock = false;
			m_StayTriggeredRockEntityIdList.Clear();
			UnregisterOnPauseCallback();
			UnregisterSwitchHeroCallback();
			UnregisterOnEnterBattleCallback();
			EnsurePlayerVisible();
			StopOtherRockEffectCoroutine();
			StopHideRock();
			StopCompletedDown();
			StopSingleRockMove();
			StopRemainingRocksMove();
			RemoveAllPermanentEffect();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BH_End");
			AudioManager.Play(m_MissStep.value);
			StartMoveRemainingRocks(-1f);
			ClearRockTriggerCount();
			m_CurActiveCount.value = 0;
			m_PlayableReset.Call(m_CurFlow);
		}
	}

	private void ClearRockTriggerCount()
	{
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			item.Value.triggerOnce = 0;
		}
	}

	private EntityHandle GetEntityHandle(PuzzleRockData rockData)
	{
		if (rockData == null || rockData.entityId <= 0)
		{
			return null;
		}
		return EntityManager.GetEntity(rockData.entityId);
	}

	private PuzzleRockData GetRockDataByPlayableId(int playableId)
	{
		if (!m_PuzzleRockDataDict.TryGetValue(playableId, out var value))
		{
			return null;
		}
		return value;
	}

	private PuzzleRockData GetRockDataByRockEntity(EntityHandle rockEntity)
	{
		if (rockEntity == null || !rockEntity.IsValid())
		{
			return null;
		}
		int entityId = rockEntity.entity.data.entityId;
		return GetRockDataByRockEntityId(entityId);
	}

	private PuzzleRockData GetRockDataByRockEntityId(int entityId)
	{
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			if (item.Value.entityId == entityId)
			{
				return item.Value;
			}
		}
		return null;
	}

	private bool CheckPlayableCompleteState()
	{
		bool result = true;
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			PuzzleRockData value = item.Value;
			if (!value.IsActiveRock() && !value.IsTransmitRock())
			{
				result = false;
			}
		}
		return result;
	}

	private void ColliderListenerHandler(bool isEntry, bool isRemove)
	{
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			PuzzleRockData value = item.Value;
			bool flag = value.IsEntryRock();
			if (isEntry != flag || !(GetEntityHandle(value)?.GetEntity<AliveEntity>()?.model is ICollider collider))
			{
				continue;
			}
			if (isRemove)
			{
				if (m_RangeEnterHandlerByRockEntityId.TryGetValue(value.entityId, out var value2))
				{
					collider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, value2);
					m_RangeEnterHandlerByRockEntityId.Remove(value.entityId);
				}
				if (m_RangeStayHandlerByRockEntityId.TryGetValue(value.entityId, out var value3))
				{
					collider.RemoveCollisionProbeStayHandler(null, ECollisionMask.Hero, value3);
					m_RangeStayHandlerByRockEntityId.Remove(value.entityId);
				}
				if (m_RangeExitHandlerByRockEntityId.TryGetValue(value.entityId, out var value4))
				{
					collider.RemoveCollisionProbeExitHandler(null, ECollisionMask.Hero, value4);
					m_RangeExitHandlerByRockEntityId.Remove(value.entityId);
				}
				continue;
			}
			int rockEntityId = value.entityId;
			if (!m_RangeEnterHandlerByRockEntityId.TryGetValue(rockEntityId, out var value5))
			{
				value5 = (ICollisionProbe probe) =>
				{
					OnCollisionProbeEnter(probe, rockEntityId);
				};
				m_RangeEnterHandlerByRockEntityId.set_Item(rockEntityId, value5);
			}
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, value5);
			if (!m_RangeStayHandlerByRockEntityId.TryGetValue(rockEntityId, out var value6))
			{
				value6 = (ICollisionProbe probe) =>
				{
					OnCollisionProbeStay(probe, rockEntityId);
				};
				m_RangeStayHandlerByRockEntityId.set_Item(rockEntityId, value6);
			}
			collider.AddCollisionProbeStayHandler(null, isTrigger: true, ECollisionMask.Hero, value6);
			if (!m_RangeExitHandlerByRockEntityId.TryGetValue(rockEntityId, out var value7))
			{
				value7 = (ICollisionProbe probe) =>
				{
					OnCollisionProbeExit(probe, rockEntityId);
				};
				m_RangeExitHandlerByRockEntityId.set_Item(rockEntityId, value7);
			}
			collider.AddCollisionProbeExitHandler(null, isTrigger: true, ECollisionMask.Hero, value7);
		}
	}

	private void RemoveAllRockColliderListener()
	{
		ColliderListenerHandler(isEntry: true, isRemove: true);
		ColliderListenerHandler(isEntry: false, isRemove: true);
		m_RangeStayHandlerByRockEntityId.Clear();
		m_RangeExitHandlerByRockEntityId.Clear();
		m_RangeEnterHandlerByRockEntityId.Clear();
	}

	private void StopByMounting()
	{
		if (m_IsStartPlay)
		{
			ResetPlayable();
		}
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue(m_TipContentKey.value));
	}

	private bool CheckHeroValid(EntityHandle entityHandle)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity.entity.data.entityType == EEntityType.Mount)
		{
			StopByMounting();
			return false;
		}
		HeroEntity heroEntity = entityHandle?.GetEntity<HeroEntity>();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			if (controllingEntity.entity.data.entityId == entityHandle.entity.data.entityId)
			{
				StopByMounting();
			}
			return false;
		}
		return true;
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe, int rockEntityId)
	{
		if (!m_RockTriggerState || m_IsPlayableFinish || !CheckHeroValid((probe as IEntityCollisionProbe)?.entityHandle))
		{
			return;
		}
		PuzzleRockData rockDataByRockEntityId = GetRockDataByRockEntityId(rockEntityId);
		if (rockDataByRockEntityId != null && rockDataByRockEntityId.entityId != 0)
		{
			TryTriggerActiveRock(rockDataByRockEntityId);
			if (!m_StayTriggeredRockEntityIdList.Contains(rockDataByRockEntityId.entityId))
			{
				m_StayTriggeredRockEntityIdList.Add(rockDataByRockEntityId.entityId);
			}
		}
	}

	private void OnCollisionProbeStay(ICollisionProbe probe, int rockEntityId)
	{
		if (m_RockTriggerState && !m_IsPlayableFinish && !m_StayTriggeredRockEntityIdList.Contains(rockEntityId) && CheckHeroValid((probe as IEntityCollisionProbe)?.entityHandle))
		{
			PuzzleRockData rockDataByRockEntityId = GetRockDataByRockEntityId(rockEntityId);
			if (rockDataByRockEntityId != null && rockDataByRockEntityId.entityId != 0)
			{
				TryTriggerActiveRock(rockDataByRockEntityId);
				m_StayTriggeredRockEntityIdList.Add(rockDataByRockEntityId.entityId);
			}
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe, int rockEntityId)
	{
		if (m_RockTriggerState && !m_IsPlayableFinish)
		{
			m_StayTriggeredRockEntityIdList.Remove(rockEntityId);
			if (m_TransmitDestEntityId != 0 && rockEntityId == m_TransmitDestEntityId)
			{
				m_TransmitDestEntityId = 0;
			}
		}
	}

	private void PlayDownRockEffect(EntityHandle rockEntity, PuzzleRockData rockData)
	{
		if (rockData.IsCommonRock() || rockData.IsEntryRock() || rockData.IsDoubleRock())
		{
			PlaySingleRockEffect(GetEffectConfig().rockSingleActive, rockEntity, 2f);
			AddSingelRockPermanentEffect(GetEffectConfig().rockSinglePermanent, rockEntity);
		}
	}

	private void PlayDownRockEffect_DoubleRock(EntityHandle rockEntity, PuzzleRockData rockData)
	{
		if (rockData.IsCommonRock() || rockData.IsEntryRock() || rockData.IsDoubleRock())
		{
			PlaySingleRockEffect(GetEffectConfig().rockSingleActive, rockEntity, 2f);
			AddSingelRockPermanentEffect(GetEffectConfig().rockDoubleSecondPermanent, rockEntity);
		}
	}

	private int PlaySingleRockEffect(string mediaStr, EntityHandle entityHandle, float duration)
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaStr);
		if (mediaPack == null)
		{
			return -1;
		}
		return MediaPackUtility.MediaPackPlay(mediaPack, entityHandle, duration, Vector3.zero, Vector3.one, EEffectBindType.Local);
	}

	private void AddSingelRockPermanentEffect(string mediaPackName, EntityHandle rockEntity)
	{
		int num = PlaySingleRockEffect(mediaPackName, rockEntity, -1f);
		if (num >= 0)
		{
			m_AllPermanentEffect.TryAdd(num, rockEntity);
		}
	}

	private void PlayOtherRockEffect(string mediaStr)
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaStr);
		if (!(mediaPack == null))
		{
			StopOtherRockEffectCoroutine();
			long num = CoroutineManager.Start(PlayOtherRockEffectByFrame(mediaPack));
			if (num > 0)
			{
				m_PlayOtherRockEffectCoroutineId = num;
			}
		}
	}

	private void StopOtherRockEffectCoroutine()
	{
		if (m_PlayOtherRockEffectCoroutineId > 0)
		{
			CoroutineManager.Stop(m_PlayOtherRockEffectCoroutineId);
			m_PlayOtherRockEffectCoroutineId = -1L;
		}
	}

	private IEnumerator PlayOtherRockEffectByFrame(TDMediaPack media)
	{
		if (media == null || m_RemainingRockEntityList == null || m_RemainingRockEntityList.Count == 0)
		{
			yield break;
		}
		int createdInFrame = 0;
		foreach (EntityHandle remainingRockEntity in m_RemainingRockEntityList)
		{
			MediaPackUtility.MediaPackPlay(media, remainingRockEntity, 2f, Vector3.zero, Vector3.one, EEffectBindType.Local);
			createdInFrame++;
			if (createdInFrame >= 3)
			{
				createdInFrame = 0;
				yield return null;
			}
		}
	}

	private void ShowAllDefaultPermanentEffect()
	{
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			PuzzleRockData value = item.Value;
			if (value.IsTransmitRock())
			{
				EntityHandle entityHandle = GetEntityHandle(value);
				if (entityHandle != null)
				{
					AddSingelRockPermanentEffect(GetEffectConfig().rockTransmitPermanent, entityHandle);
				}
			}
		}
	}

	private void RemoveSingleRockPermanentEffect(EntityHandle rockEntity)
	{
		if (rockEntity?.entity == null || m_AllPermanentEffect.Count == 0)
		{
			return;
		}
		int entityId = rockEntity.entity.data.entityId;
		int num = -1;
		foreach (KeyValuePair<int, EntityHandle> item in m_AllPermanentEffect)
		{
			EntityHandle value = item.Value;
			if (value != null && value.entity?.data?.entityId == entityId)
			{
				num = item.Key;
				break;
			}
		}
		if (num >= 0)
		{
			MediaPackUtility.MediaPackRemoveImmediately(rockEntity, num);
			m_AllPermanentEffect.Remove(num);
		}
	}

	private void RemoveAllPermanentEffect()
	{
		if (m_AllPermanentEffect.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, EntityHandle> item in m_AllPermanentEffect)
		{
			MediaPackUtility.MediaPackRemoveImmediately(item.Value, item.Key);
		}
		m_AllPermanentEffect.Clear();
	}

	private void StartMoveRemainingRocks(float moveDeltaY)
	{
		StopSingleRockMove();
		StopMoveRemainingRocks();
		if (m_RemainingRockEntityList == null || m_RemainingRockEntityList.Count == 0 || Mathf.Approximately(moveDeltaY, 0f))
		{
			return;
		}
		float moveDistance = Mathf.Max(0f, m_RockMoveDistance.value);
		if (Mathf.Approximately(moveDistance, 0f))
		{
			return;
		}
		TriggerVisiableRock(isShow: true);
		Dictionary<EntityHandle, Vector3> startPosMap = new Dictionary<EntityHandle, Vector3>(m_RemainingRockEntityList.Count);
		foreach (KeyValuePair<int, PuzzleRockData> item in m_PuzzleRockDataDict)
		{
			PuzzleRockData value = item.Value;
			if (!value.IsEntryRock() || m_IsPlayableFinish)
			{
				EntityHandle entityHandle = GetEntityHandle(value);
				if (entityHandle != null)
				{
					startPosMap.set_Item(entityHandle, (moveDeltaY > 0f) ? value.dowmPos : value.originPos);
				}
			}
		}
		if (startPosMap.Count == 0)
		{
			return;
		}
		float num = Mathf.Max(0.02f, m_RockMoveTimerInterval.value);
		int repeatCount = Mathf.Max(1, Mathf.CeilToInt(moveDistance / num));
		int stepIndex = 0;
		PlayOtherRockEffect(GetEffectConfig().rockMoveSmoke);
		m_RemainingRockMoveDeltaY = moveDeltaY;
		m_RemainingRockMoveStartPosMap = startPosMap;
		m_RemainingRockMoveTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			stepIndex++;
			float num2 = Mathf.Clamp01((float)stepIndex / (float)repeatCount);
			float num3 = ((moveDeltaY > 0f) ? 1f : (-1f)) * moveDistance * num2;
			foreach (KeyValuePair<EntityHandle, Vector3> item2 in startPosMap)
			{
				Entity entity = item2.Key?.entity;
				if (entity != null)
				{
					Vector3 value2 = item2.Value;
					value2.y += num3;
					entity.transform.position = value2;
				}
			}
			if (stepIndex >= repeatCount)
			{
				OnRemainingRocksMoveFinished(moveDeltaY);
				StopMoveRemainingRocks();
			}
		}, num, repeatCount, "Playable_Puzzle_RemainingRock_Move");
	}

	public void StartMoveSingleRockDown(EntityHandle rockEntity, PuzzleRockData rockData)
	{
		CompleteRemainingRocksMoveImmediately();
		float moveDistance = Mathf.Max(0f, m_SingleRockMoveDistance.value);
		if (Mathf.Approximately(moveDistance, 0f))
		{
			return;
		}
		Entity ent = rockEntity?.entity;
		if (ent == null)
		{
			return;
		}
		Vector3 startPos = ent.transform.position;
		float interval = Mathf.Max(0.02f, m_RockMoveTimerInterval.value);
		float stepMoveDistance = Mathf.Max(0f, m_SingleRockMoveIntervalToDistance.value);
		if (Mathf.Approximately(stepMoveDistance, 0f))
		{
			stepMoveDistance = moveDistance;
		}
		int repeatCount = Mathf.Max(1, Mathf.CeilToInt(moveDistance / stepMoveDistance));
		int stepIndex = 0;
		PlaySingleRockEffect(GetEffectConfig().rockMoveSmoke, rockEntity, 2f);
		int item = TimerMgr.instance.Repeat((float _) =>
		{
			stepIndex++;
			Vector3 vector = startPos;
			float num = Mathf.Min((float)stepIndex * stepMoveDistance, moveDistance);
			vector.y -= num;
			ent.transform.position = vector;
			if (stepIndex >= repeatCount)
			{
				if (rockData.IsDoubleRock())
				{
					PlayDownRockEffect_DoubleRock(rockEntity, rockData);
				}
				else
				{
					PlayDownRockEffect(rockEntity, rockData);
				}
				if (m_IsPlayableFinish)
				{
					RemoveAllPermanentEffect();
				}
				m_RockTriggerState = true;
			}
		}, interval, repeatCount, "Playable_Puzzle_SingleRock_Down");
		m_SingleRockMoveTimerIds.Add(item);
	}

	public void StopRemainingRocksMove()
	{
		StopMoveRemainingRocks();
	}

	private void StopSingleRockMove()
	{
		if (m_SingleRockMoveTimerIds.Count == 0)
		{
			return;
		}
		foreach (int singleRockMoveTimerId in m_SingleRockMoveTimerIds)
		{
			TimerMgr.instance.Stop(singleRockMoveTimerId);
		}
		m_SingleRockMoveTimerIds.Clear();
	}

	private void OnRemainingRocksMoveFinished(float moveDeltaY)
	{
		if (!(moveDeltaY < 0f))
		{
			return;
		}
		m_HideRockTimerId = TimerMgr.instance.Once((float dt) =>
		{
			ColliderListenerHandler(isEntry: false, isRemove: true);
			TriggerVisiableRock(isShow: false);
			if (m_IsPlayableFinish)
			{
				ColliderListenerHandler(isEntry: true, isRemove: true);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, m_EntryRockEntity.value.entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
				ColliderListenerHandler(isEntry: true, isRemove: true);
			}
		}, m_HideRockTime.value);
	}

	private void CompleteRemainingRocksMoveImmediately()
	{
		if (m_RemainingRockMoveTimerId < 0 || m_RemainingRockMoveStartPosMap == null)
		{
			return;
		}
		float num = Mathf.Max(0f, m_RockMoveDistance.value);
		float num2 = ((m_RemainingRockMoveDeltaY > 0f) ? 1f : (-1f));
		foreach (KeyValuePair<EntityHandle, Vector3> item in m_RemainingRockMoveStartPosMap)
		{
			Entity entity = item.Key?.entity;
			if (entity != null)
			{
				Vector3 value = item.Value;
				value.y += num2 * num;
				entity.transform.position = value;
			}
		}
		OnRemainingRocksMoveFinished(m_RemainingRockMoveDeltaY);
		StopMoveRemainingRocks();
	}

	private void StopMoveRemainingRocks()
	{
		if (m_RemainingRockMoveTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_RemainingRockMoveTimerId);
			m_RemainingRockMoveTimerId = -1;
		}
		m_RemainingRockMoveDeltaY = 0f;
		m_RemainingRockMoveStartPosMap = null;
	}

	private void StopCompletedDown()
	{
		if (m_CompletedDownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_CompletedDownTimerId);
			m_CompletedDownTimerId = -1;
		}
	}

	private void StopHideRock()
	{
		if (m_HideRockTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_HideRockTimerId);
			m_HideRockTimerId = -1;
		}
	}

	private void EnsurePlayerVisible()
	{
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity != null)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
		}
	}

	private void TriggerVisiableRock(bool isShow)
	{
		foreach (EntityHandle remainingRockEntity in m_RemainingRockEntityList)
		{
			Entity entity = remainingRockEntity?.entity;
			if (entity != null)
			{
				AzurWorld.visbleMgr.SetEntityVisible(isShow, entity.data.entityId, EEntityHideSource.BluePrintCommon_1);
			}
		}
		if (!isShow)
		{
			m_RockTriggerState = true;
		}
	}

	private void RegisterOnEnterBattleCallback()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
	}

	private void UnregisterOnEnterBattleCallback()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
	}

	private void OnEnterBattle(EWorldEvent et, VarList data)
	{
		if (m_IsStartPlay)
		{
			ResetPlayable();
		}
	}

	private void RegisterOnPauseCallback()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
	}

	private void UnregisterOnPauseCallback()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
	}

	private void OnPauseWorld(EWorldEvent et, VarList data)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.UnitLogic) || AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			m_PauseBlockReTriggerReset = true;
		}
	}

	private void OnResumeWorld(EWorldEvent et, VarList data)
	{
		if (m_PauseBlockReTriggerReset)
		{
			TimerMgr.instance.Once(ResetPauseBlockReTriggerReset, 0.05f);
		}
	}

	private void ResetPauseBlockReTriggerReset(float _)
	{
		m_PauseBlockReTriggerReset = false;
	}

	private void RegisterSwitchHeroCallback()
	{
		EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroStartBlock);
		EventManager.AddEvent(EEventType.SwitchHeroEntityEnd, OnSwitchHeroEndUnblock);
	}

	private void UnregisterSwitchHeroCallback()
	{
		EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroStartBlock);
		EventManager.RemoveEvent(EEventType.SwitchHeroEntityEnd, OnSwitchHeroEndUnblock);
	}

	private void OnSwitchHeroStartBlock(EEventType eventType, BaseEventArgs args)
	{
		if (m_IsStartPlay)
		{
			m_PauseBlockReTriggerReset = true;
		}
	}

	private void OnSwitchHeroEndUnblock(EEventType eventType, BaseEventArgs args)
	{
		if (m_PauseBlockReTriggerReset)
		{
			TimerMgr.instance.Once(ResetPauseBlockReTriggerReset, 0.05f, "Playable_PuzzleCollider_SwitchHero_Unblock");
		}
	}
}
