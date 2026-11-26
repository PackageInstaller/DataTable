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
using Protocal.Cs;

namespace Azur.Gameplay.Abyss;

public class AbyssTargetComponent : AzurUnitComponent
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private Dictionary<int, AbyssTargetData> m_TargetDict;

	private readonly List<AbyssChallengeData> m_ChallengeList = new List<AbyssChallengeData>();

	private TDAbbysLevel m_LevelConf;

	private bool m_IsShow;

	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	private AbyssLevelUnit m_AbyssLevelUnit => m_Target as AbyssLevelUnit;

	private int m_graphOwnerRid => m_AbyssLevelUnit.abyssLevelData.graphOwnerRid;

	private int m_DungeonId => m_AbyssLevelUnit.abyssLevelData.dungeonId;

	private int m_LevelId => m_AbyssLevelUnit.abyssLevelData.levelId;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Abyss));
		}
		return m_ChallengeHandle;
	}

	protected override void OnCreate()
	{
		m_TargetDict = AzurCollectionPool<Dictionary<int, AbyssTargetData>, KeyValuePair<int, AbyssTargetData>>.Get();
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssWorldMapCreated, OnAbyssWorldMapCreated);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
	}

	protected override void OnDispose()
	{
		Stop();
	}

	public void SetDungeonChallenge()
	{
		m_LevelConf = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData(m_LevelId);
		InitChallenge();
	}

	public void RefreshChallengeByServer(ChallengeTaskStatus task1Status, ChallengeTaskStatus task2Status, ChallengeTaskStatus task3Status)
	{
		SetChallengeStatus(0, GetChallengeState(task1Status));
		SetChallengeStatus(1, GetChallengeState(task2Status));
		SetChallengeStatus(2, GetChallengeState(task3Status));
	}

	public void RefreshChallengeByServer(List<ChallengeTaskNode> taskTagsLists)
	{
		for (int i = 0; i < taskTagsLists.Count; i++)
		{
			ChallengeTaskNode challengeTaskNode = taskTagsLists.get_Item(i);
			SetChallengeStatus(i, GetChallengeState(challengeTaskNode.status));
		}
	}

	public void SetChallengeStatus(int index, EChallengeState state)
	{
		if (index >= 0 && index < m_ChallengeList.Count)
		{
			AbyssChallengeData value = m_ChallengeList.get_Item(index);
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

	private void OnAbyssWorldMapCreated(EAbyssEvent ev, VarList args)
	{
		if (args != null && args.count >= 1)
		{
			OnWorldMapCreated(args.GetInt(0));
		}
	}

	private void OnBluePrintLoadEnd(EAbyssEvent ev, VarList args)
	{
		if (ev == EAbyssEvent.AbyssGraphLoadEnd)
		{
			AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.SetChallengeTarget, OnAbyssSetTarget);
			AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.SetChallengeTarget, OnAbyssSetTarget);
		}
	}

	private void OnAbyssSetTarget(EGraphSendEventType type, VarList args)
	{
		if (type != EGraphSendEventType.SetChallengeTarget)
		{
			return;
		}
		if (args == null || args.count < 5)
		{
			MJLog.LogError("[深渊挑战目标] 设置目标事件参数不足", ELogModule.Abyss);
			return;
		}
		int num = args.GetInt(0);
		EChallengeType groupType = (EChallengeType)args.GetInt(1);
		string text = args.GetString(2);
		string text2 = args.GetString(3);
		int nodeId = args.GetInt(4);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			MJLog.LogError("[深渊挑战目标] 设置目标事件参数无效 index={0}", num, ELogModule.Abyss);
			return;
		}
		AbyssTargetSetData targetData = new AbyssTargetSetData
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
		foreach (KeyValuePair<int, AbyssTargetData> item in m_TargetDict)
		{
			AbyssTargetData value = item.Value;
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
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Abyss && m_TargetDict.Count > 0)
		{
			m_IsShow = true;
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Abyss));
		}
	}

	private void EnsureChallengeUi()
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Abyss));
			m_ChallengeHandle.ClearTargets();
		}
	}

	private void SetTargetData(AbyssTargetSetData data)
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

	private void InitTargetData(AbyssTargetSetData data)
	{
		EnsureChallengeUi();
		int condId = CreateWorldCondition(data.condition, data.languageKey);
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
		if (cond == null)
		{
			MJLog.LogError("[深渊挑战目标] 条件创建失败 index={0}", data.index, ELogModule.Abyss);
			return;
		}
		AbyssTargetData value = new AbyssTargetData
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
			if (value.spawnerId != 0)
			{
				foreach (TDWorldmap item in TDWorldmapTable.GetAllDataBySpawnerId(AzurWorld.Instance.CurWorldId, value.spawnerId))
				{
					if (item.id != 0 && !list.Contains(item.id))
					{
						list.Add(item.id);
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
	}

	private void RemoveTargetData(int index)
	{
		if (m_TargetDict.ContainsKey(index))
		{
			AbyssTargetData abyssTargetData = m_TargetDict.get_Item(index);
			m_TargetDict.Remove(index);
			int itemId = abyssTargetData.itemId;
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
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Abyss));
			m_ChallengeHandle.ClearTargets();
		}
		if (m_LevelConf.id == 0 || m_ChallengeList.Count > 0)
		{
			return;
		}
		List<string> challengeConditionList = m_LevelConf.GetChallengeConditionList();
		if (challengeConditionList == null || challengeConditionList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < challengeConditionList.Count; i++)
		{
			List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
			challengeConditionList.get_Item(i).ToListInt(ref resultList);
			int num = ((resultList.Count > 0) ? resultList.get_Item(0) : 0);
			AzurCollectionPool<List<int>, int>.Release(resultList);
			if (num != 0)
			{
				string content = ((i < m_LevelConf.challengeDes.Count) ? m_LevelConf.challengeDes.get_Item(i).value : string.Empty);
				AbyssChallengeData item = new AbyssChallengeData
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
					m_ChallengeHandle.UpdateItemStatus(id, EChallengeStatus.Success);
				}
				m_ChallengeList.Add(item);
			}
		}
	}

	private void RefreshStatusToRunning()
	{
		Dictionary<int, AbyssTargetData> dictionary = AzurCollectionPool<Dictionary<int, AbyssTargetData>, KeyValuePair<int, AbyssTargetData>>.Get();
		foreach (KeyValuePair<int, AbyssTargetData> item in m_TargetDict)
		{
			if (item.Value.state == EChallengeState.Start)
			{
				AbyssTargetData value = item.Value;
				value.state = EChallengeState.Running;
				dictionary.Add(item.Key, value);
			}
		}
		foreach (KeyValuePair<int, AbyssTargetData> item2 in dictionary)
		{
			m_TargetDict.set_Item(item2.Key, item2.Value);
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, AbyssTargetData>, KeyValuePair<int, AbyssTargetData>>.Release(dictionary);
	}

	private int CreateWorldCondition(string condition, string languageKey)
	{
		List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
		condition.ToListInt(ref resultList);
		if (resultList.get_Item(0) == 2500)
		{
			resultList.Add(1);
		}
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
		foreach (KeyValuePair<int, AbyssTargetData> item in m_TargetDict)
		{
			if (item.Value.condId == id)
			{
				int key = item.Key;
				AbyssTargetData value = item.Value;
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

	public void Stop()
	{
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssWorldMapCreated, OnAbyssWorldMapCreated);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		if (m_TargetDict != null)
		{
			foreach (KeyValuePair<int, AbyssTargetData> item in m_TargetDict)
			{
				AzurWorld.ConditionMgr.Free(item.Value.condId);
			}
			m_TargetDict.Clear();
			AzurCollectionPool<Dictionary<int, AbyssTargetData>, KeyValuePair<int, AbyssTargetData>>.Release(m_TargetDict);
			m_TargetDict = null;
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
}
