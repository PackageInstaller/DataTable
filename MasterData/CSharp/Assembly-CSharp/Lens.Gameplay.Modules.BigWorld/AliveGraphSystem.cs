using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveGraphSystem : BaseManualUpdateSystem, ITransmit, IDeading
{
	private Dictionary<int, GraphOwner> m_graphOwners;

	private List<BehaviourTreeOwner> m_behaviourTreeOwners = new List<BehaviourTreeOwner>();

	private List<FlowScriptController> m_flowScriptControllers = new List<FlowScriptController>();

	private List<FSMOwner> m_fsmOwners = new List<FSMOwner>();

	private EntityHandle m_aliveEntity;

	private GameObject m_gameObject;

	private bool m_isSimulate;

	private bool m_setBTRunning;

	private bool m_isMonsterAIHost;

	public override string className { get; set; } = "AliveGraphSystem";

	public override bool isUpdateFrameAble { get; }

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		if (m_graphOwners == null)
		{
			m_graphOwners = new Dictionary<int, GraphOwner>();
		}
		else
		{
			m_graphOwners.Clear();
		}
		m_aliveEntity = entity;
		m_gameObject = m_aliveEntity.GetEntity<AliveEntity>().transform.gameObject;
		AliveGraphSystem aliveGraphSystem = this;
		int setBTRunning;
		AliveEntity entity2;
		if (!Macro.IsBattleSimulator)
		{
			entity2 = entity.GetEntity<AliveEntity>();
			setBTRunning = ((entity2 is MonsterEntity || entity2 is KiBoVersusBaseEntity) ? 1 : 0);
		}
		else
		{
			setBTRunning = 0;
		}
		aliveGraphSystem.m_setBTRunning = (byte)setBTRunning != 0;
		AliveGraphSystem aliveGraphSystem2 = this;
		entity2 = entity.GetEntity<AliveEntity>();
		aliveGraphSystem2.m_isMonsterAIHost = entity2 is MonsterEntity || entity2 is KiBoVersusBaseEntity;
		try
		{
			LoadAI();
		}
		catch (Exception exception)
		{
			LogManager.LogError("单位[" + m_aliveEntity.GetEntity<AliveEntity>().data.configName + "]行为树加载失败，错误原因见下条");
			Debug.LogException(exception);
		}
		try
		{
			LoadGraph();
		}
		catch (Exception exception2)
		{
			LogManager.LogError("单位[" + m_aliveEntity.GetEntity<AliveEntity>().data.configName + "]蓝图加载失败，错误原因见下条");
			Debug.LogException(exception2);
		}
	}

	private void LoadAI()
	{
		string aiPath = m_aliveEntity.GetEntity<AliveEntity>().data.aiPath;
		m_isSimulate = false;
		if (Macro.IsBattleSimulator)
		{
			m_isSimulate = BattleSimulatorManager.instance.isAutoFight;
		}
		if (string.IsNullOrEmpty(aiPath))
		{
			return;
		}
		BehaviourTree behaviourTree = GraphManager.Get(aiPath) as BehaviourTree;
		if (behaviourTree == null)
		{
			LogManager.LogError("单位[" + m_aliveEntity.GetEntity<AliveEntity>().data.configName + "]从路径[" + aiPath + "]加载行为树失败");
			return;
		}
		GraphOwner graphOwner = AttachGraph(behaviourTree);
		m_aliveEntity.GetEntity<AliveEntity>().ai = graphOwner as BehaviourTreeOwner;
		EEntityType entityType = m_aliveEntity.GetEntity<AliveEntity>().data.entityType;
		if (entityType == EEntityType.Hero)
		{
			HeroData heroData = m_aliveEntity.GetEntity<AliveEntity>().data as HeroData;
			behaviourTree.repeat = m_isSimulate || (heroData?.IsAIControl ?? false);
			graphOwner.StopGraph();
			return;
		}
		behaviourTree.repeat = true;
		if (entityType == EEntityType.Pet || entityType == EEntityType.KiBoAiFriend || entityType == EEntityType.KiBoBoss)
		{
			graphOwner.StopGraph();
		}
		else
		{
			graphOwner.StartGraph();
		}
	}

	private void LoadGraph()
	{
		if (m_aliveEntity.entity is ItemEntity itemEntity && !string.IsNullOrEmpty(itemEntity.data.graphPath))
		{
			Graph graph = GraphManager.Get(itemEntity.data.graphPath);
			AttachGraph(graph).StartGraph();
		}
	}

	public GraphOwner AttachGraph(Graph graph)
	{
		if (graph is FlowScript)
		{
			FlowScriptController flowScriptController = m_gameObject.AddComponent<FlowScriptController>();
			flowScriptController.updateMode = Graph.UpdateMode.Manual;
			flowScriptController.graph = graph;
			flowScriptController.entityHandle = m_aliveEntity;
			if (m_aliveEntity.GetEntity<AliveEntity>().data.entityType != EEntityType.Item)
			{
				flowScriptController.firstActivation = GraphOwner.FirstActivation.Async;
				flowScriptController.disableAction = GraphOwner.DisableAction.PauseBehaviour;
				flowScriptController.Initialize();
			}
			else
			{
				flowScriptController.firstActivation = GraphOwner.FirstActivation.Async;
				flowScriptController.disableAction = GraphOwner.DisableAction.PauseBehaviour;
				flowScriptController.onGraphDeserializeCallback = SetItemExposedParam;
				flowScriptController.Initialize();
			}
			m_graphOwners.Add(flowScriptController.azurGraphOwnerData.rid, flowScriptController);
			m_flowScriptControllers.Add(flowScriptController);
			return flowScriptController;
		}
		if (graph is BehaviourTree)
		{
			BehaviourTreeOwner behaviourTreeOwner = m_gameObject.AddComponent<BehaviourTreeOwner>();
			behaviourTreeOwner.updateMode = Graph.UpdateMode.Manual;
			behaviourTreeOwner.graph = graph;
			behaviourTreeOwner.entityHandle = m_aliveEntity;
			behaviourTreeOwner.firstActivation = GraphOwner.FirstActivation.Async;
			behaviourTreeOwner.disableAction = GraphOwner.DisableAction.PauseBehaviour;
			behaviourTreeOwner.onGraphDeserializeCallback = SetItemExposedParam;
			behaviourTreeOwner.preInitializeSubGraphs = true;
			behaviourTreeOwner.Initialize();
			m_graphOwners.Add(behaviourTreeOwner.azurGraphOwnerData.rid, behaviourTreeOwner);
			m_behaviourTreeOwners.Add(behaviourTreeOwner);
			return behaviourTreeOwner;
		}
		return null;
	}

	public void ChangeAI(BehaviourTree tree)
	{
		if (m_behaviourTreeOwners.Count == 0)
		{
			AttachGraph(tree);
		}
		BehaviourTreeOwner behaviourTreeOwner = m_behaviourTreeOwners.get_Item(0);
		behaviourTreeOwner.StopBehaviour();
		behaviourTreeOwner.graph = tree;
		behaviourTreeOwner.ManualStart();
		behaviourTreeOwner.StartGraph();
	}

	public void ResumeAI()
	{
		foreach (BehaviourTreeOwner behaviourTreeOwner in m_behaviourTreeOwners)
		{
			behaviourTreeOwner.StopBehaviour();
		}
	}

	public void StartAI()
	{
		foreach (BehaviourTreeOwner behaviourTreeOwner in m_behaviourTreeOwners)
		{
			behaviourTreeOwner.ManualStart();
		}
	}

	private static bool ShouldSyncBlackboard(EntityHandle handle)
	{
		if (Macro.IsBattleSimulator)
		{
			return false;
		}
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity is MonsterEntity || entity is KiBoVersusBaseEntity)
		{
			return entity.shouldSync;
		}
		return false;
	}

	public override void OnReset()
	{
		if (ShouldSyncBlackboard(m_aliveEntity))
		{
			ServiceProxy.Instance.Get<BlackboardService>().RemoveListener(m_aliveEntity);
		}
		foreach (KeyValuePair<int, GraphOwner> graphOwner in m_graphOwners)
		{
			graphOwner.Value.StopBehaviour();
			UnityEngine.Object.DestroyImmediate(graphOwner.Value);
		}
		m_graphOwners.Clear();
		m_behaviourTreeOwners.Clear();
		m_flowScriptControllers.Clear();
		m_fsmOwners.Clear();
		m_aliveEntity = null;
		m_gameObject = null;
		m_setBTRunning = false;
		m_isMonsterAIHost = false;
		base.OnReset();
	}

	private void SetItemExposedParam(int rid)
	{
		if (!m_graphOwners.TryGetValue(rid, out var value))
		{
			return;
		}
		if (m_aliveEntity.entity is ItemEntity itemEntity)
		{
			TDBattlefieldItem itemConfig = itemEntity.data.itemConfig;
			if (itemConfig.param != null)
			{
				foreach (KeyValuePair<string, float> item in itemConfig.param)
				{
					value.SetExposedParameterValue(item.Key, (float)item.Value.ToFloat());
				}
			}
			if (itemConfig.stringParam == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, string> item2 in itemConfig.stringParam)
				{
					value.SetExposedParameterValue(item2.Key, item2.Value);
				}
				return;
			}
		}
		if (m_aliveEntity.entity is HeroEntity heroEntity && heroEntity.data.IsWorldAI)
		{
			AliveData data = m_aliveEntity.GetEntity<AliveEntity>().data;
			TDWorldAi data2 = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(data.behaviorTreeID);
			if (data2 != null)
			{
				if (data2.paramFloat != null)
				{
					foreach (KeyValuePair<string, float> item3 in data2.paramFloat)
					{
						value.SetExposedParameterValue(item3.Key, TryGetUnitPropertyParam(item3.Key, out var param, data, (TDUnitProperty config) => config.paramFloat) ? param : item3.Value);
					}
					SetUnitPropertyNewParame(data2.paramFloat, data, value);
				}
				if (data2.paramStr != null)
				{
					foreach (KeyValuePair<string, string> item4 in data2.paramStr)
					{
						value.SetExposedParameterValue(item4.Key, TryGetUnitPropertyParam(item4.Key, out var param2, data, (TDUnitProperty config) => config.paramStr) ? param2 : item4.Value);
					}
					SetUnitPropertyNewParame(data2.paramStr, data, value);
				}
				if (data2.paramInt != null)
				{
					foreach (KeyValuePair<string, int> item5 in data2.paramInt)
					{
						value.SetExposedParameterValue(item5.Key, TryGetUnitPropertyParam(item5.Key, out var param3, data, (TDUnitProperty config) => config.paramInt) ? param3 : item5.Value);
					}
					SetUnitPropertyNewParame(data2.paramInt, data, value);
				}
				foreach (KeyValuePair<string, bool> boolParam in data2.GetBoolParamList())
				{
					value.SetExposedParameterValue(boolParam.Key, TryGetUnitPropertyParam(boolParam.Key, out var param4, data, (TDUnitProperty config) => config.paramBool) ? param4 : boolParam.Value);
				}
				SetUnitPropertyNewParame(data2.GetBoolParamList(), data, value);
			}
			TrySyncBlackboard(value, m_aliveEntity);
			return;
		}
		AliveData data3 = m_aliveEntity.GetEntity<AliveEntity>().data;
		TDBattleBehaviortree data4 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data3.behaviorTreeID);
		if (data4 != null)
		{
			if (data4.paramFloat != null)
			{
				foreach (KeyValuePair<string, float> item6 in data4.paramFloat)
				{
					value.SetExposedParameterValue(item6.Key, TryGetUnitPropertyParam(item6.Key, out var param5, data3, (TDUnitProperty config) => config.paramFloat) ? param5 : item6.Value);
				}
				SetUnitPropertyNewParame(data4.paramFloat, data3, value);
			}
			if (data4.paramStr != null)
			{
				foreach (KeyValuePair<string, string> item7 in data4.paramStr)
				{
					value.SetExposedParameterValue(item7.Key, TryGetUnitPropertyParam(item7.Key, out var param6, data3, (TDUnitProperty config) => config.paramStr) ? param6 : item7.Value);
				}
				SetUnitPropertyNewParame(data4.paramStr, data3, value);
			}
			if (data4.paramInt != null)
			{
				foreach (KeyValuePair<string, int> item8 in data4.paramInt)
				{
					value.SetExposedParameterValue(item8.Key, TryGetUnitPropertyParam(item8.Key, out var param7, data3, (TDUnitProperty config) => config.paramInt) ? param7 : item8.Value);
				}
				SetUnitPropertyNewParame(data4.paramInt, data3, value);
			}
			if (data4.paramBool != null)
			{
				foreach (KeyValuePair<string, bool> item9 in data4.paramBool)
				{
					value.SetExposedParameterValue(item9.Key, TryGetUnitPropertyParam(item9.Key, out var param8, data3, (TDUnitProperty config) => config.paramBool) ? param8 : item9.Value);
				}
				SetUnitPropertyNewParame(data4.paramBool, data3, value);
			}
		}
		TrySyncBlackboard(value, m_aliveEntity);
	}

	private void TrySyncBlackboard(GraphOwner graphOwner, EntityHandle aliveEntity)
	{
		if (ShouldSyncBlackboard(aliveEntity) && graphOwner is BehaviourTreeOwner { behaviour: var behaviour } && behaviour != null)
		{
			BlackboardService blackboardService = ServiceProxy.Instance.Get<BlackboardService>();
			blackboardService.RemoveListener(aliveEntity);
			blackboardService.SyncBlackboard(aliveEntity, behaviour);
			blackboardService.AddListener(aliveEntity, behaviour);
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	private bool IsBattleAIBlocked()
	{
		if (Macro.BLOCK_MONSTER_BATTLE_AI)
		{
			return m_isMonsterAIHost;
		}
		return false;
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (IsBattleAIBlocked())
		{
			return;
		}
		using (new ProfilerScopeName("AliveGraphSystem::OnUpdateDeltaTime"))
		{
			if (m_aliveEntity.GetEntity<AliveEntity>().data.aiProperty.isAiRunInService)
			{
				return;
			}
			for (int i = 0; i < m_graphOwners.Count; i++)
			{
				if (m_graphOwners.get_Item(i).isRunning && !m_graphOwners.get_Item(i).isPaused && m_graphOwners.get_Item(i).initialized)
				{
					if (m_setBTRunning)
					{
						ServiceProxy.Instance.Get<BlackboardService>().TrySetBTRunning(m_aliveEntity);
					}
					m_graphOwners.get_Item(i).UpdateBehaviour(deltaTime * m_aliveEntity.GetEntity<AliveEntity>().timeScale);
				}
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (IsBattleAIBlocked())
		{
			return false;
		}
		if (m_aliveEntity == null || m_aliveEntity.GetEntity<AliveEntity>().data.aiProperty.isAiRunInService)
		{
			return false;
		}
		foreach (GraphOwner value in m_graphOwners.Values)
		{
			if (value.isRunning && !value.isPaused && value.initialized)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SwitchHeroBehavior:
		{
			if (!(args is SwitchHeroBehaviorArgs switchHeroBehaviorArgs) || !(m_aliveEntity.GetEntity<AliveEntity>().data is HeroData heroData3))
			{
				break;
			}
			PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
			if (playerEntity == null || playerEntity.data.controllingEntity == null || playerEntity.data.controllingEntity.GetEntity<AliveEntity>() == null)
			{
				break;
			}
			bool flag2 = playerEntity.data.controllingEntity.GetEntity<AliveEntity>().data.entityId != heroData3.entityId;
			if (switchHeroBehaviorArgs.isOpen || (!flag2 && (heroData3.IsAIControl || m_isSimulate || playerEntity.data.isAFK)))
			{
				foreach (BehaviourTreeOwner behaviourTreeOwner2 in m_behaviourTreeOwners)
				{
					behaviourTreeOwner2.RestartBehaviour();
					behaviourTreeOwner2.StartGraph();
				}
				break;
			}
			{
				foreach (BehaviourTreeOwner behaviourTreeOwner3 in m_behaviourTreeOwners)
				{
					behaviourTreeOwner3.StopGraph();
				}
				break;
			}
		}
		case ETransmitType.SwitchHeroFinish:
		{
			if (!(m_aliveEntity.GetEntity<AliveEntity>().data is HeroData heroData2))
			{
				break;
			}
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity.data.controllingEntity.GetEntity<AliveEntity>().data.entityId == heroData2.entityId && (heroData2.IsAIControl || m_isSimulate || entity.data.isAFK))
			{
				break;
			}
			{
				foreach (BehaviourTreeOwner behaviourTreeOwner4 in m_behaviourTreeOwners)
				{
					behaviourTreeOwner4.StopGraph();
				}
				break;
			}
		}
		case ETransmitType.ResetBehaviourTreeParameters:
			ResetBehaviourTreeParameters();
			break;
		case ETransmitType.EntityInitDone:
		{
			BaseData data = m_aliveEntity.entity.data;
			if (data != null && data.entityType != EEntityType.Hero)
			{
				StartAI();
			}
			break;
		}
		case ETransmitType.OverrideBevTreeParams:
			if (args is OverrideParamsData overrideParamsData && m_aliveEntity.GetEntity<AliveEntity>().data is HeroData { IsAIControl: not false } && m_behaviourTreeOwners.Count != 0)
			{
				BehaviourTreeOwner behaviourTreeOwner = m_behaviourTreeOwners.get_Item(0);
				if (!(behaviourTreeOwner == null))
				{
					GraphHelper.OverrideGraphParams(behaviourTreeOwner, overrideParamsData.intOverrideParamDict);
					GraphHelper.OverrideGraphParams(behaviourTreeOwner, overrideParamsData.floatOverrideParamDict);
					GraphHelper.OverrideGraphParams(behaviourTreeOwner, overrideParamsData.stringOverrideParamDict);
					GraphHelper.OverrideGraphParams(behaviourTreeOwner, overrideParamsData.v3OverrideParamDict);
					GraphHelper.OverrideGraphParams(behaviourTreeOwner, overrideParamsData.boolOverrideParamDict);
				}
			}
			break;
		case ETransmitType.HeroAutoFightStateChange:
		{
			if (!(args is CommonValueTransmitArgs commonValueTransmitArgs))
			{
				break;
			}
			bool flag = commonValueTransmitArgs.GetBool();
			if (flag)
			{
				foreach (BehaviourTreeOwner behaviourTreeOwner5 in m_behaviourTreeOwners)
				{
					behaviourTreeOwner5.RestartBehaviour();
					behaviourTreeOwner5.StartGraph();
				}
			}
			else
			{
				foreach (BehaviourTreeOwner behaviourTreeOwner6 in m_behaviourTreeOwners)
				{
					behaviourTreeOwner6.StopGraph();
				}
			}
			m_aliveEntity.GetEntity<HeroEntity>()?.handler.onHeroAutoFightModeChange.Invoke(flag);
			break;
		}
		}
	}

	public void OnDeading()
	{
		foreach (KeyValuePair<int, GraphOwner> graphOwner in m_graphOwners)
		{
			graphOwner.Value.StopBehaviour();
			ExternalManager.Destroy(graphOwner.Value);
		}
	}

	private bool TryGetUnitPropertyParam<T>(string key, out T param, AliveData data, Func<TDUnitProperty, Dictionary<string, T>> dictionarySelector)
	{
		TDUnitProperty unitPropertyConfig = data.unitPropertyConfig;
		if (unitPropertyConfig != default(TDUnitProperty))
		{
			Dictionary<string, T> dictionary = dictionarySelector?.Invoke(unitPropertyConfig);
			if (dictionary != null && dictionary.TryGetValue(key, out var value))
			{
				param = value;
				return true;
			}
		}
		param = default;
		return false;
	}

	private void SetUnitPropertyNewParame<T>(Dictionary<string, T> oldDic, AliveData data, GraphOwner graphOwner)
	{
		TDUnitProperty unitPropertyConfig = data.unitPropertyConfig;
		if (!(unitPropertyConfig != default(TDUnitProperty)))
		{
			return;
		}
		if (typeof(T) == typeof(float))
		{
			Dictionary<string, float> paramFloat = unitPropertyConfig.paramFloat;
			if (paramFloat == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, float> item in paramFloat)
				{
					string key = item.Key;
					if (!oldDic.ContainsKey(key))
					{
						graphOwner.SetExposedParameterValue(key, item.Value);
					}
				}
				return;
			}
		}
		if (typeof(T) == typeof(string))
		{
			Dictionary<string, string> paramStr = unitPropertyConfig.paramStr;
			if (paramStr == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, string> item2 in paramStr)
				{
					string key2 = item2.Key;
					if (!oldDic.ContainsKey(key2))
					{
						graphOwner.SetExposedParameterValue(key2, item2.Value);
					}
				}
				return;
			}
		}
		if (typeof(T) == typeof(int))
		{
			Dictionary<string, int> paramInt = unitPropertyConfig.paramInt;
			if (paramInt == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, int> item3 in paramInt)
				{
					string key3 = item3.Key;
					if (!oldDic.ContainsKey(key3))
					{
						graphOwner.SetExposedParameterValue(key3, item3.Value);
					}
				}
				return;
			}
		}
		if (!(typeof(T) == typeof(bool)))
		{
			return;
		}
		Dictionary<string, bool> paramBool = unitPropertyConfig.paramBool;
		if (paramBool == null)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item4 in paramBool)
		{
			string key4 = item4.Key;
			if (!oldDic.ContainsKey(key4))
			{
				graphOwner.SetExposedParameterValue(key4, item4.Value);
			}
		}
	}

	private void ResetBehaviourTreeParameters()
	{
		if (m_aliveEntity.GetEntity<AliveEntity>().ai == null)
		{
			return;
		}
		HeroData data = m_aliveEntity.GetData<HeroData>();
		if (data != null && data.IsWorldAI)
		{
			ResetBehaviourTreeParameters_World();
			return;
		}
		TDBattleBehaviortree data2 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(m_aliveEntity.GetEntity<AliveEntity>().data.behaviorTreeID);
		if (!(data2 == null))
		{
			if (data2.paramFloat != null)
			{
				GraphHelper.OverrideGraphFloatParams(m_aliveEntity.GetEntity<AliveEntity>().ai, data2.paramFloat);
			}
			if (data2.paramStr != null)
			{
				GraphHelper.OverrideGraphParams(m_aliveEntity.GetEntity<AliveEntity>().ai, data2.paramStr);
			}
			if (data2.paramInt != null)
			{
				GraphHelper.OverrideGraphParams(m_aliveEntity.GetEntity<AliveEntity>().ai, data2.paramInt);
			}
			if (data2.paramBool != null)
			{
				GraphHelper.OverrideGraphParams(m_aliveEntity.GetEntity<AliveEntity>().ai, data2.paramBool);
			}
		}
	}

	private void ResetBehaviourTreeParameters_World()
	{
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(m_aliveEntity.GetEntity<AliveEntity>().data.behaviorTreeID);
		if (!(data == null))
		{
			GraphHelper.OverrideBehaviourGraphParams(data, m_aliveEntity.GetEntity<AliveEntity>().ai.behaviour);
		}
	}
}
