using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;

namespace Azur.Gameplay.CulTrial;

public class CulTrialTargetComponent : AzurUnitComponent
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private Dictionary<int, CulTrialTargetData> m_TargetDict;

	private readonly List<CulTrialChallengeData> m_ChallengeList = new List<CulTrialChallengeData>();

	private TDDungeon m_DungeonConf;

	private bool m_IsShow;

	private CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

	private CulTrialLevelUnit m_CulTrialLevelUnit => m_Target as CulTrialLevelUnit;

	private CulTrialWorldMapComponent m_WorldMap => m_CulTrialLevelUnit.GetComponent<CulTrialWorldMapComponent>();

	private int m_graphOwnerRid => m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid;

	private int m_DungeonId => m_CulTrialLevelUnit.culTrialLevelData.dungeonId;

	private int m_ServerStar => m_CulTrialLevelUnit.culTrialLevelData.serverLastStar;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.CulTrial), showTargetPage: false);
		}
		return m_ChallengeHandle;
	}

	protected override void OnCreate()
	{
		m_TargetDict = AzurCollectionPool<Dictionary<int, CulTrialTargetData>, KeyValuePair<int, CulTrialTargetData>>.Get();
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialWorldMapCreated, OnCulTrialWorldMapCreated);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialSetDungeonChallenge, OnCulTrialSetDungeonChallenge);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialRefreshDungeonChallenge, OnCulTrialRefreshDungeonChallenge);
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnBluePrintLoadEnd);
	}

	protected override void OnDispose()
	{
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialWorldMapCreated, OnCulTrialWorldMapCreated);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialSetDungeonChallenge, OnCulTrialSetDungeonChallenge);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialRefreshDungeonChallenge, OnCulTrialRefreshDungeonChallenge);
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnBluePrintLoadEnd);
		if (m_TargetDict != null)
		{
			foreach (KeyValuePair<int, CulTrialTargetData> item in m_TargetDict)
			{
				AzurWorld.ConditionMgr.Free(item.Value.condId);
			}
			m_TargetDict.Clear();
			AzurCollectionPool<Dictionary<int, CulTrialTargetData>, KeyValuePair<int, CulTrialTargetData>>.Release(m_TargetDict);
			m_TargetDict = null;
		}
		for (int i = 0; i < m_ChallengeList.Count; i++)
		{
			AzurWorld.ConditionMgr.Free(m_ChallengeList.get_Item(i).condId);
		}
		m_ChallengeList.Clear();
		if (m_IsShow)
		{
			m_IsShow = false;
			m_ChallengeHandle.ClearTargets();
			m_ChallengeHandle.CloseChallengeTarget();
		}
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
	}

	private void OnBluePrintLoadEnd(ECulTrialEvent ev, VarList args)
	{
		if (ev == ECulTrialEvent.CulTrialGraphLoadEnd)
		{
			AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.SetChallengeTarget, OnCulTrialSetTarget);
			AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.SetChallengeTarget, OnCulTrialSetTarget);
		}
	}

	private void OnCulTrialSetDungeonChallenge(ECulTrialEvent ev, VarList args)
	{
		if (ev == ECulTrialEvent.CulTrialSetDungeonChallenge)
		{
			m_DungeonConf = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_DungeonId);
			InitChallenge();
		}
	}

	private void OnCulTrialRefreshDungeonChallenge(ECulTrialEvent ev, VarList args)
	{
		if (ev != ECulTrialEvent.CulTrialRefreshDungeonChallenge)
		{
			return;
		}
		for (int i = 0; i < m_ChallengeList.Count; i++)
		{
			CulTrialChallengeData value = m_ChallengeList.get_Item(i);
			value.state = ((!CheckServerSuccess(i)) ? EChallengeState.Start : EChallengeState.Success);
			if (value.state == EChallengeState.Success)
			{
				AzurWorld.ConditionMgr.Free(value.condId);
				value.condId = 0;
			}
			m_ChallengeList.set_Item(i, value);
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Content = value.content,
				Id = value.itemId,
				challengeState = ((value.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
			});
		}
	}

	private bool CheckServerSuccess(int index)
	{
		int num = 1 << index;
		return (m_ServerStar & num) != 0;
	}

	public void SetChallengeStatus(int index, EChallengeState state)
	{
		if (index >= 0 && index < m_ChallengeList.Count)
		{
			CulTrialChallengeData value = m_ChallengeList.get_Item(index);
			if (value.state != state)
			{
				value.state = state;
				m_ChallengeList.set_Item(index, value);
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Content = value.content,
					Id = value.itemId,
					challengeState = GetChallengeStatus(value.state)
				});
			}
		}
	}

	private void OnCulTrialWorldMapCreated(ECulTrialEvent ev, VarList args)
	{
		if (args != null && args.count >= 1)
		{
			OnWorldMapCreated(args.GetInt(0));
		}
	}

	private void OnCulTrialSetTarget(EGraphSendEventType type, VarList args)
	{
		if (type != EGraphSendEventType.SetChallengeTarget)
		{
			return;
		}
		if (args == null || args.count < 5)
		{
			MJLog.LogError("[养成试炼挑战目标] 设置目标事件参数不足", ELogModule.CulTrial);
			return;
		}
		int num = args.GetInt(0);
		EChallengeType groupType = (EChallengeType)args.GetInt(1);
		string text = args.GetString(2);
		string text2 = args.GetString(3);
		int nodeId = args.GetInt(4);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			MJLog.LogError("[养成试炼挑战目标] 设置目标事件参数无效 index={0}", num, ELogModule.CulTrial);
			return;
		}
		CulTrialTargetSetData targetData = new CulTrialTargetSetData
		{
			index = num,
			groupType = groupType,
			condition = text,
			languageKey = text2,
			startTime = 0L,
			limitTime = 0L,
			callback = OnSetTargetCallback,
			nodeId = nodeId
		};
		SetTargetData(targetData);
	}

	private void OnSetTargetCallback(int index, bool isSuccess)
	{
		if (m_TargetDict.TryGetValue(index, out var value))
		{
			VarList varList = VarList.Get() < value.nodeId < index < (isSuccess ? 1 : 0);
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.SetChallengeTargetResult, varList);
		}
	}

	private void OnWorldMapCreated(int worldMapId)
	{
		if (worldMapId == 0)
		{
			return;
		}
		int num = 0;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			num = data.spawnerId;
		}
		foreach (KeyValuePair<int, CulTrialTargetData> item in m_TargetDict)
		{
			CulTrialTargetData value = item.Value;
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(value.condId);
			if (cond == null || cond.GetCondType() != ECondType.WorldObjChangerNum)
			{
				continue;
			}
			List<int> condList = cond.GetCondList();
			value.worldMapId = condList.get_Item(3);
			value.spawnerId = condList.get_Item(1);
			if (value.spawnerId == 0 || num == 0 || value.spawnerId != num)
			{
				continue;
			}
			IReadOnlyList<ChallengeItem> allItem = m_ChallengeHandle.GetAllItem();
			ChallengeItemDungeon challengeItemDungeon = null;
			if (allItem != null)
			{
				foreach (ChallengeItem item2 in allItem)
				{
					if (item2 is ChallengeItemDungeon challengeItemDungeon2 && challengeItemDungeon2.Id == value.itemId)
					{
						challengeItemDungeon = challengeItemDungeon2;
						break;
					}
				}
			}
			if (challengeItemDungeon != null)
			{
				if (challengeItemDungeon.worldMapIdList.Contains(worldMapId))
				{
					continue;
				}
				List<int> list = AzurCollectionPool<List<int>, int>.Get();
				for (int i = 0; i < challengeItemDungeon.worldMapIdList.Count; i++)
				{
					int num2 = challengeItemDungeon.worldMapIdList.get_Item(i);
					ObjectServerData serverData = AzurWorld.service.map.GetServerData(num2);
					if (serverData == null || !serverData.complete)
					{
						list.Add(num2);
					}
				}
				list.Add(worldMapId);
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Id = value.itemId,
					worldMapIdList = list
				});
				AzurCollectionPool<List<int>, int>.Release(list);
			}
			else
			{
				List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
				list2.Add(worldMapId);
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Id = value.itemId,
					worldMapIdList = list2
				});
				AzurCollectionPool<List<int>, int>.Release(list2);
			}
		}
	}

	private void OnTransferSceneComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.CulTrial && m_TargetDict.Count > 0)
		{
			m_IsShow = true;
		}
	}

	private void EnsureChallengeUi()
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle.ClearTargets();
		}
	}

	private void SetTargetData(CulTrialTargetSetData data)
	{
		EnsureChallengeUi();
		if (!m_TargetDict.ContainsKey(data.index))
		{
			InitTargetData(data);
			return;
		}
		RemoveTargetData(data.index);
		InitTargetData(data);
	}

	private void InitTargetData(CulTrialTargetSetData data)
	{
		EnsureChallengeUi();
		int condId = CreateWorldCondition(data.condition, data.languageKey);
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
		if (cond == null)
		{
			MJLog.LogError("[养成试炼挑战目标] 条件创建失败 index={0}", data.index, ELogModule.CulTrial);
			return;
		}
		CulTrialTargetData value = new CulTrialTargetData
		{
			condId = condId,
			state = EChallengeState.Start,
			groupType = data.groupType,
			startTime = data.startTime,
			nodeId = data.nodeId
		};
		List<int> list = new List<int>();
		if (cond != null && cond.GetCondType() == ECondType.WorldObjChangerNum)
		{
			List<int> condList = cond.GetCondList();
			value.worldMapId = condList.get_Item(3);
			value.spawnerId = condList.get_Item(1);
			if (value.worldMapId != 0)
			{
				list.Add(value.worldMapId);
			}
			if (value.spawnerId != 0 && m_WorldMap != null)
			{
				foreach (int item in m_WorldMap.GetCreatedWorldMapIdsBySpawnerId(value.spawnerId))
				{
					if (item != 0 && !list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		value.limitTime = data.limitTime;
		value.content = ((cond != null) ? cond.ShowMsg() : string.Empty);
		value.callback = data.callback;
		EItemGroup itemGroup = EItemGroup.Main;
		if (data.groupType == EChallengeType.Temporary)
		{
			itemGroup = EItemGroup.Subordinate;
		}
		int itemId = EnsureChallengeHandle().AddItem(new ChallengeItemDungeonInitData
		{
			itemType = EChallengeTargetItemType.Dungeon,
			Content = value.content,
			index = data.index,
			worldMapIdList = list,
			itemGroup = itemGroup
		});
		value.itemId = itemId;
		m_TargetDict.Add(data.index, value);
		if (m_CulTrialLevelUnit.CheckInfinity() && cond is WorldObjChangerNumCond worldCond)
		{
			UpdateWorldObjTargetData(worldCond);
		}
	}

	private void UpdateWorldObjTargetData(WorldObjChangerNumCond worldCond)
	{
		int trialId = m_CulTrialMgr.GetTrialId();
		int curWorldId = AzurWorld.Instance.CurWorldId;
		List<int> list = new List<int>();
		for (int i = 1; i < m_CulTrialLevelUnit.culTrialLevelData.waves; i++)
		{
			TDGameEventsCulTrialWave config = TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetConfig(trialId, i);
			if (config.worldMapId == null || config.worldMapId.Count == 0)
			{
				MJLog.LogError("trialId:{0} waveId:{1}配置的worldMapId为空，策划检查下配置", trialId, i, ELogModule.CulTrial);
				continue;
			}
			foreach (int item in config.worldMapId)
			{
				TDWorldmap data = TDWorldmapTable.GetData(item, curWorldId);
				if (data == null)
				{
					MJLog.LogError("worldMapId:{0}在{1}场景下不存在，策划检查下配置", item, curWorldId, ELogModule.CulTrial);
					continue;
				}
				int id = data.id;
				list.Add(id);
			}
		}
		worldCond.SetVariable(list);
	}

	private void RemoveTargetData(int index)
	{
		if (m_TargetDict.ContainsKey(index))
		{
			CulTrialTargetData culTrialTargetData = m_TargetDict.get_Item(index);
			m_TargetDict.Remove(index);
			int itemId = culTrialTargetData.itemId;
			if (itemId != -1)
			{
				m_ChallengeHandle.RemoveItem(itemId);
			}
		}
	}

	private void InitChallenge()
	{
		if (m_DungeonId == 0)
		{
			return;
		}
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle.ClearTargets();
		}
		if (m_DungeonConf.id == 0 || m_ChallengeList.Count > 0)
		{
			return;
		}
		List<string> challengeConditionList = m_DungeonConf.GetChallengeConditionList();
		for (int i = 0; i < challengeConditionList.Count; i++)
		{
			string logicStr = challengeConditionList.get_Item(i);
			LangString challengeCondDesc = m_DungeonConf.GetChallengeCondDesc(i);
			int num = CreateConditionFromLogicString(logicStr);
			if (num != 0)
			{
				string content = ((challengeCondDesc != null) ? challengeCondDesc.value : string.Empty);
				CulTrialChallengeData item = new CulTrialChallengeData
				{
					condId = num,
					groupType = EChallengeType.TimeLimited,
					state = EChallengeState.Start,
					content = content
				};
				if (item.state == EChallengeState.Success)
				{
					item.condId = 0;
				}
				int id = (item.itemId = EnsureChallengeHandle().AddItem(new ChallengeItemDungeonInitData
				{
					itemType = EChallengeTargetItemType.Dungeon,
					Content = item.content,
					index = i,
					itemGroup = EItemGroup.Subordinate
				}));
				if (item.state == EChallengeState.Success)
				{
					m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
					{
						Content = item.content,
						Id = id,
						challengeState = ((item.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
					});
				}
				m_ChallengeList.Add(item);
			}
		}
	}

	private void RefreshStatusToRunning()
	{
		Dictionary<int, CulTrialTargetData> dictionary = AzurCollectionPool<Dictionary<int, CulTrialTargetData>, KeyValuePair<int, CulTrialTargetData>>.Get();
		foreach (KeyValuePair<int, CulTrialTargetData> item in m_TargetDict)
		{
			if (item.Value.state == EChallengeState.Start)
			{
				CulTrialTargetData value = item.Value;
				value.state = EChallengeState.Running;
				dictionary.Add(item.Key, value);
			}
		}
		foreach (KeyValuePair<int, CulTrialTargetData> item2 in dictionary)
		{
			m_TargetDict.set_Item(item2.Key, item2.Value);
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, CulTrialTargetData>, KeyValuePair<int, CulTrialTargetData>>.Release(dictionary);
	}

	private int CreateConditionFromLogicString(string logicStr)
	{
		if (string.IsNullOrWhiteSpace(logicStr))
		{
			return 0;
		}
		ConditionData conditionData = ConditionLogicStringParser.ParseLogicString(logicStr);
		if (conditionData == null)
		{
			return 0;
		}
		return AzurWorld.ConditionMgr.CreateCond(conditionData, ChallengeConditionCallback)?.GetId() ?? 0;
	}

	private int CreateWorldCondition(string condition, string languageKey)
	{
		List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
		condition.ToListInt(ref resultList);
		int result = AzurWorld.ConditionMgr.CreateCond(resultList, languageKey, ConditionCallback);
		resultList.Clear();
		AzurCollectionPool<List<int>, int>.Release(resultList);
		return result;
	}

	private void ConditionCallback(int id)
	{
		RefreshStatusToRunning();
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(id);
		if (cond == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CulTrialTargetData> item in m_TargetDict)
		{
			if (item.Value.condId == id)
			{
				int key = item.Key;
				CulTrialTargetData value = item.Value;
				if (cond.CheckCond())
				{
					value.state = EChallengeState.Success;
					value.condId = 0;
					value.content = cond.ShowMsg();
					m_TargetDict.set_Item(key, value);
					AzurWorld.ConditionMgr.Free(id);
					value.callback?.Invoke(key, arg2: true);
				}
				else
				{
					value.content = cond.ShowMsg();
					m_TargetDict.set_Item(key, value);
				}
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Content = value.content,
					Id = value.itemId,
					challengeState = ((value.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
				});
				break;
			}
		}
	}

	private void ChallengeConditionCallback(int id)
	{
		if (m_ChallengeList.Count == 0)
		{
			return;
		}
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(id);
		if (cond == null)
		{
			return;
		}
		int num = -1;
		CulTrialChallengeData value = default;
		for (int i = 0; i < m_ChallengeList.Count; i++)
		{
			if (m_ChallengeList.get_Item(i).condId == id)
			{
				value = m_ChallengeList.get_Item(i);
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			if (cond.CheckCond())
			{
				value.state = EChallengeState.Success;
				AzurWorld.ConditionMgr.Free(id);
				value.condId = 0;
			}
			m_ChallengeList.set_Item(num, value);
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Content = value.content,
				Id = value.itemId,
				challengeState = ((value.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
			});
		}
	}

	private EChallengeState GetChallengeState(ChallengeTaskStatus status)
	{
		return status switch
		{
			ChallengeTaskStatus.ChallengeTaskStatusCompleted => EChallengeState.Success, 
			ChallengeTaskStatus.ChallengeTaskStatusFailed => EChallengeState.Fail, 
			ChallengeTaskStatus.ChallengeTaskStatusInProgress => EChallengeState.Running, 
			_ => EChallengeState.None, 
		};
	}

	private EChallengeStatus GetChallengeStatus(EChallengeState state)
	{
		return state switch
		{
			EChallengeState.Success => EChallengeStatus.Success, 
			EChallengeState.Fail => EChallengeStatus.Fail, 
			EChallengeState.Start => EChallengeStatus.Running, 
			_ => EChallengeStatus.None, 
		};
	}
}
