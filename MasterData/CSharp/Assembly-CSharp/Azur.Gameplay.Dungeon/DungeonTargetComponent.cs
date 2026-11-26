using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.ScreenGuide;

namespace Azur.Gameplay.Dungeon;

public class DungeonTargetComponent : IDungeonComponent, IClass
{
	private struct TargetData
	{
		public int condId;

		public EChallengeType groupType;

		public EChallengeState state;

		public long startTime;

		public long limitTime;

		public string content;

		public Action<int, bool> callback;

		public int itemId;

		public int worldMapId;

		public int spawnerId;

		public EGuideIconType guideIconType;
	}

	private struct ChallengeData
	{
		public int condId;

		public EChallengeType groupType;

		public EChallengeState state;

		public string content;

		public int itemId;
	}

	private ChallengeOperateHandle m_ChallengeHandle;

	private long m_DungeonStartTime;

	private long m_DungeonLimitTime;

	private EChallengeState m_DungeonState;

	private Dictionary<int, TargetData> m_DungeonTargetDict;

	private bool m_IsShow;

	private DungeonPlaying m_DungeonPlaying;

	private int m_ServerStar;

	private int m_DungeonId;

	private TDDungeon m_DungeonConf;

	private List<ChallengeData> m_DungeonChallengeList = new List<ChallengeData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Dungeon));
		}
		return m_ChallengeHandle;
	}

	public void OnReset()
	{
		Stop();
		m_DungeonPlaying = null;
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.DungeonTarget;
	}

	public void Init(IDungeonComponentData data)
	{
		m_DungeonTargetDict = AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Get();
		m_DungeonChallengeList.Clear();
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnCutWorldComplete);
	}

	public void SetDungeonPlaying(DungeonPlaying dungeonPlaying)
	{
		m_DungeonPlaying = dungeonPlaying;
	}

	public void Execute(IDungeonComponentData data)
	{
		throw new NotImplementedException();
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon && m_DungeonTargetDict.Count > 0)
		{
			m_IsShow = true;
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Dungeon));
		}
	}

	public void Refresh(IDungeonComponentData data)
	{
		if (data is DungeonTargetSetData targetData)
		{
			SetTargetData(targetData);
		}
		if (data is DungeonChallengeSetData dungeonChallengeSetData)
		{
			m_ServerStar = dungeonChallengeSetData.serverStar;
			m_DungeonId = dungeonChallengeSetData.dungeonId;
			m_DungeonConf = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_DungeonId);
			InitChallenge();
		}
		if (data is DungeonChallengeRefreshData dungeonChallengeRefreshData)
		{
			m_ServerStar = dungeonChallengeRefreshData.serverStar;
			RefreshChallengeByServer(dungeonChallengeRefreshData.overrideStatus);
		}
		if (data is DungeonTargetSetStatus dungeonTargetSetStatus)
		{
			if (m_DungeonTargetDict.TryGetValue(dungeonTargetSetStatus.index, out var value))
			{
				value.state = dungeonTargetSetStatus.state;
				m_DungeonTargetDict.set_Item(dungeonTargetSetStatus.index, value);
			}
			if (dungeonTargetSetStatus.state == EChallengeState.Hide)
			{
				if (m_DungeonTargetDict.TryGetValue(dungeonTargetSetStatus.index, out var value2))
				{
					m_ChallengeHandle.RemoveItem(value2.itemId);
				}
				m_DungeonTargetDict.Remove(dungeonTargetSetStatus.index);
			}
		}
		if (data is DungeonStatusData dungeonStatusData)
		{
			if (dungeonStatusData.limitTime != 0L)
			{
				m_DungeonLimitTime = dungeonStatusData.limitTime;
				m_DungeonStartTime = dungeonStatusData.startTime;
			}
			m_DungeonState = dungeonStatusData.state;
		}
		if (!(data is DungeonCreateWorldObject dungeonCreateWorldObject))
		{
			return;
		}
		int num = 0;
		if (dungeonCreateWorldObject.worldMapId != 0)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(dungeonCreateWorldObject.worldMapId, AzurWorld.Instance.CurWorldId);
			if (data2 != null)
			{
				num = data2.spawnerId;
			}
		}
		foreach (KeyValuePair<int, TargetData> item in m_DungeonTargetDict)
		{
			TargetData value3 = item.Value;
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(value3.condId);
			if (cond == null || cond.GetCondType() != ECondType.WorldObjChangerNum)
			{
				continue;
			}
			List<int> condList = cond.GetCondList();
			value3.worldMapId = condList.get_Item(3);
			value3.spawnerId = condList.get_Item(1);
			if (value3.spawnerId == 0 || num == 0 || value3.spawnerId != num || dungeonCreateWorldObject.worldMapId == 0)
			{
				continue;
			}
			IReadOnlyList<ChallengeItem> allItem = m_ChallengeHandle.GetAllItem();
			ChallengeItemDungeon challengeItemDungeon = null;
			if (allItem != null)
			{
				foreach (ChallengeItem item2 in allItem)
				{
					if (item2 is ChallengeItemDungeon challengeItemDungeon2 && challengeItemDungeon2.Id == value3.itemId)
					{
						challengeItemDungeon = challengeItemDungeon2;
						break;
					}
				}
			}
			if (challengeItemDungeon != null)
			{
				if (challengeItemDungeon.worldMapIdList.Contains(dungeonCreateWorldObject.worldMapId))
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
				list.Add(dungeonCreateWorldObject.worldMapId);
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Id = value3.itemId,
					spawnerId = value3.spawnerId,
					worldMapIdList = list,
					challengeState = challengeItemDungeon.Status
				});
				AzurCollectionPool<List<int>, int>.Release(list);
			}
			else
			{
				List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
				list2.Add(dungeonCreateWorldObject.worldMapId);
				m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
				{
					Id = value3.itemId,
					spawnerId = value3.spawnerId,
					worldMapIdList = list2
				});
				AzurCollectionPool<List<int>, int>.Release(list2);
			}
		}
	}

	private void InitChallenge()
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle.ClearTargets();
		}
		if (m_DungeonChallengeList.Count > 0)
		{
			ShowChallengeTargetIfHasData();
			return;
		}
		List<string> dungeonChallenge = GetDungeonChallenge();
		for (int i = 0; i < dungeonChallenge.Count; i++)
		{
			string logicStr = dungeonChallenge.get_Item(i);
			LangString dungeonChallengeDes = GetDungeonChallengeDes(i);
			int num = CreateConditionFromLogicString(logicStr);
			if (num != 0)
			{
				string content = ((dungeonChallengeDes != null) ? dungeonChallengeDes.value : string.Empty);
				ChallengeData item = new ChallengeData
				{
					condId = num,
					groupType = EChallengeType.TimeLimited,
					state = ((!CheckServerSuccess(i)) ? EChallengeState.Start : EChallengeState.Success),
					content = content
				};
				if (item.state == EChallengeState.Success && item.condId != 0)
				{
					AzurWorld.ConditionMgr.Free(item.condId);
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
				m_DungeonChallengeList.Add(item);
			}
		}
		ShowChallengeTargetIfHasData();
	}

	private void RefreshChallengeByServer(bool overrideStatus)
	{
		for (int i = 0; i < m_DungeonChallengeList.Count; i++)
		{
			ChallengeData value = m_DungeonChallengeList.get_Item(i);
			EChallengeState state;
			if (CheckServerSuccess(i))
			{
				state = EChallengeState.Success;
			}
			else
			{
				state = (overrideStatus ? EChallengeState.Fail : EChallengeState.Running);
			}
			value.state = state;
			if (value.state == EChallengeState.Success && value.condId != 0)
			{
				AzurWorld.ConditionMgr.Free(value.condId);
				value.condId = 0;
			}
			m_DungeonChallengeList.set_Item(i, value);
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Content = value.content,
				Id = value.itemId,
				challengeState = ((value.state == EChallengeState.Success) ? EChallengeStatus.Success : ((value.state != EChallengeState.Fail) ? EChallengeStatus.Running : EChallengeStatus.Fail))
			});
		}
	}

	private LangString GetDungeonChallengeDes(int index)
	{
		return m_DungeonConf.challengeDes.SafeGetDataSlient(index);
	}

	private int CreateWorldCondition(List<int> condition, string languageKey)
	{
		return AzurWorld.ConditionMgr.CreateCond(condition, languageKey, ConditionCallback);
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
		return AzurWorld.ConditionMgr.CreateCond(conditionData, ConditionCallback)?.GetId() ?? 0;
	}

	private bool CheckServerSuccess(int index)
	{
		int num = 1 << index;
		return (m_ServerStar & num) != 0;
	}

	private List<string> GetDungeonChallenge()
	{
		return m_DungeonConf.GetChallengeConditionList();
	}

	public void Update(float deltaTime)
	{
	}

	private void SetTargetData(DungeonTargetSetData data)
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle.ClearTargets();
		}
		if (!m_DungeonTargetDict.ContainsKey(data.index))
		{
			InitTargetData(data);
			return;
		}
		RemoveTargetData(data);
		InitTargetData(data);
	}

	private void InitTargetData(DungeonTargetSetData data)
	{
		if (!m_IsShow)
		{
			m_IsShow = true;
			m_ChallengeHandle.ClearTargets();
		}
		int condId = CreateWorldCondition(data.condition, data.languageKey);
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
		TargetData value = new TargetData
		{
			condId = condId,
			state = EChallengeState.Start,
			groupType = data.groupType,
			startTime = data.startTime,
			guideIconType = data.guideIconType
		};
		List<int> list = new List<int>();
		if (cond.GetCondType() == ECondType.WorldObjChangerNum)
		{
			List<int> condList = cond.GetCondList();
			value.worldMapId = condList.get_Item(3);
			value.spawnerId = condList.get_Item(1);
			if (value.worldMapId != 0)
			{
				list.Add(value.worldMapId);
			}
			if (value.spawnerId != 0 && m_DungeonPlaying != null)
			{
				foreach (int item in m_DungeonPlaying.GetCreatedWorldMapIdsBySpawnerId(value.spawnerId))
				{
					if (item != 0 && !list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		value.limitTime = data.limitTime;
		value.content = cond.ShowMsg();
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
			spawnerId = value.spawnerId,
			worldMapIdList = list,
			itemGroup = itemGroup,
			guideIconType = data.guideIconType
		});
		value.itemId = itemId;
		m_DungeonTargetDict.Add(data.index, value);
		ShowChallengeTargetIfHasData();
	}

	private void ShowChallengeTargetIfHasData()
	{
		if (m_DungeonChallengeList.Count != 0 || m_DungeonTargetDict.Count != 0)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Dungeon));
		}
	}

	private void RemoveTargetData(DungeonTargetSetData data)
	{
		if (!m_DungeonTargetDict.ContainsKey(data.index))
		{
			return;
		}
		m_DungeonTargetDict.Remove(data.index);
		IReadOnlyList<ChallengeItem> allItem = m_ChallengeHandle.GetAllItem();
		int num = -1;
		for (int i = 0; i < allItem.Count; i++)
		{
			if (allItem.get_Item(i) is ChallengeItemDungeon challengeItemDungeon && challengeItemDungeon.index == data.index)
			{
				num = challengeItemDungeon.Id;
			}
		}
		if (num != -1)
		{
			m_ChallengeHandle.RemoveItem(num);
		}
	}

	private void RefreshStatusToRunning()
	{
		Dictionary<int, TargetData> dictionary = AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Get();
		foreach (KeyValuePair<int, TargetData> item in m_DungeonTargetDict)
		{
			if (item.Value.state == EChallengeState.Start)
			{
				TargetData value = item.Value;
				value.state = EChallengeState.Running;
				dictionary.Add(item.Key, value);
			}
		}
		foreach (KeyValuePair<int, TargetData> item2 in dictionary)
		{
			m_DungeonTargetDict.set_Item(item2.Key, item2.Value);
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Release(dictionary);
		if (m_DungeonState == EChallengeState.Start)
		{
			m_DungeonState = EChallengeState.Running;
		}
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

	public void Stop()
	{
		m_ServerStar = 0;
		foreach (KeyValuePair<int, TargetData> item in m_DungeonTargetDict)
		{
			if (item.Value.condId != 0)
			{
				AzurWorld.ConditionMgr.Free(item.Value.condId);
			}
		}
		m_DungeonTargetDict.Clear();
		AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Release(m_DungeonTargetDict);
		for (int i = 0; i < m_DungeonChallengeList.Count; i++)
		{
			if (m_DungeonChallengeList.get_Item(i).condId != 0)
			{
				AzurWorld.ConditionMgr.Free(m_DungeonChallengeList.get_Item(i).condId);
			}
		}
		m_DungeonChallengeList.Clear();
		if (m_IsShow)
		{
			m_IsShow = false;
			m_ChallengeHandle.ClearTargets();
			m_ChallengeHandle.CloseChallengeTarget();
		}
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnCutWorldComplete);
	}

	private void ConditionCallback(int id)
	{
		RefreshStatusToRunning();
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(id);
		int num = -1;
		foreach (KeyValuePair<int, TargetData> item in m_DungeonTargetDict)
		{
			if (item.Value.condId == id)
			{
				num = item.Key;
				break;
			}
		}
		if (num != -1)
		{
			TargetData value = m_DungeonTargetDict.get_Item(num);
			if (cond.CheckCond())
			{
				value.state = EChallengeState.Success;
				value.condId = 0;
				value.content = cond.ShowMsg();
				m_DungeonTargetDict.set_Item(num, value);
				if (id != 0)
				{
					AzurWorld.ConditionMgr.Free(id);
				}
				value.callback?.Invoke(num, arg2: true);
			}
			else
			{
				value.content = cond.ShowMsg();
				m_DungeonTargetDict.set_Item(num, value);
			}
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Content = value.content,
				Id = value.itemId,
				challengeState = ((value.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
			});
		}
		else
		{
			if (m_DungeonChallengeList.Count == 0)
			{
				return;
			}
			ChallengeData value2 = default;
			for (int i = 0; i < m_DungeonChallengeList.Count; i++)
			{
				if (m_DungeonChallengeList.get_Item(i).condId == id)
				{
					value2 = m_DungeonChallengeList.get_Item(i);
					num = i;
					break;
				}
			}
			if (cond.CheckCond())
			{
				value2.state = EChallengeState.Fail;
			}
			m_DungeonChallengeList.set_Item(num, value2);
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Content = value2.content,
				Id = value2.itemId,
				challengeState = ((value2.state != EChallengeState.Success) ? EChallengeStatus.Running : EChallengeStatus.Success)
			});
		}
	}

	public void StopCondition()
	{
		for (int i = 0; i < m_DungeonChallengeList.Count; i++)
		{
			ChallengeData value = m_DungeonChallengeList.get_Item(i);
			if (value.condId != 0)
			{
				AzurWorld.ConditionMgr.Free(value.condId);
				value.condId = 0;
				m_DungeonChallengeList.set_Item(i, value);
			}
		}
	}
}
