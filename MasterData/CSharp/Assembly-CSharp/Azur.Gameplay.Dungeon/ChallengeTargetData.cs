using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon;

[Obsolete]
public class ChallengeTargetData
{
	private struct TargetData
	{
		public int index;

		public int condId;

		public EChallengeType groupType;

		public EChallengeState state;

		public long startTime;

		public long limitTime;

		public string content;
	}

	private EChallengeGroupType m_ChallengeType;

	private long m_DungeonStartTime;

	private long m_DungeonLimitTime;

	private long m_DungeonLeftTime;

	private long m_EndWarningTime = -1L;

	private EChallengeState m_DungeonState;

	private Dictionary<int, TargetData> m_ChallengeTargetDict = new Dictionary<int, TargetData>();

	private Action m_ChallengeRestHandle;

	private Action m_ChallengeTriggerInteractionHandle;

	private Action m_ChallengeExitInteractionHandle;

	public EChallengeState currentState => m_DungeonState;

	public void Start(EChallengeGroupType groupType, long lefTime = 0L, long endWarningTime = -1L)
	{
		m_DungeonState = EChallengeState.Start;
		m_ChallengeType = groupType;
		m_DungeonLimitTime = lefTime;
		m_DungeonLeftTime = lefTime;
		m_EndWarningTime = endWarningTime;
		SyncUIData();
	}

	public void Reset(bool needSync = false)
	{
		m_ChallengeType = EChallengeGroupType.None;
		m_DungeonState = EChallengeState.None;
		m_ChallengeType = EChallengeGroupType.None;
		m_DungeonLimitTime = 0L;
		m_DungeonLeftTime = 0L;
		m_ChallengeRestHandle = null;
		m_EndWarningTime = -1L;
		foreach (KeyValuePair<int, TargetData> item in m_ChallengeTargetDict)
		{
			AzurWorld.ConditionMgr.Free(item.Value.condId);
		}
		m_ChallengeTargetDict.Clear();
		if (needSync)
		{
			SyncUIData();
		}
	}

	public void Restart()
	{
		List<TargetData> list = AzurCollectionPool<List<TargetData>, TargetData>.Get();
		foreach (KeyValuePair<int, TargetData> item in m_ChallengeTargetDict)
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(item.Value.condId);
			if (cond != null)
			{
				AzurWorld.ConditionMgr.Free(item.Value.condId);
				TargetData value = item.Value;
				List<int> condList = cond.GetCondList();
				string languageKey = cond.GetLanguageKey();
				int condId = CreateCondition(condList, languageKey);
				IWorldCond cond2 = AzurWorld.ConditionMgr.GetCond(condId);
				value.condId = condId;
				value.content = cond2.ShowMsg();
				value.state = EChallengeState.Start;
				value.groupType = item.Value.groupType;
				value.index = item.Key;
				if (value.startTime != 0L)
				{
					value.startTime = (long)TimeUtility.NowServer;
				}
				list.Add(value);
			}
		}
		m_ChallengeTargetDict.Clear();
		m_DungeonState = EChallengeState.Start;
		for (int i = 0; i < list.Count; i++)
		{
			m_ChallengeTargetDict.Add(list.get_Item(i).index, list.get_Item(i));
		}
		SyncUIData();
	}

	public void Stop()
	{
		if (m_DungeonState == EChallengeState.End)
		{
			return;
		}
		m_DungeonState = EChallengeState.End;
		SyncUIData();
		foreach (KeyValuePair<int, TargetData> item in m_ChallengeTargetDict)
		{
			AzurWorld.ConditionMgr.Free(item.Value.condId);
		}
		m_ChallengeTargetDict.Clear();
	}

	public void SetGroupStatus(bool isWin)
	{
		if (m_DungeonState != EChallengeState.Success && m_DungeonState != EChallengeState.Fail && m_DungeonState != EChallengeState.End && m_DungeonState != EChallengeState.None)
		{
			if (isWin)
			{
				m_DungeonState = EChallengeState.Success;
			}
			else
			{
				m_DungeonState = EChallengeState.Fail;
			}
			SyncUIData();
		}
	}

	public void SetLeftTime(long time)
	{
		long dungeonLeftTime = m_DungeonLeftTime;
		m_DungeonLeftTime = time;
		if (time != dungeonLeftTime)
		{
			SyncUIData();
		}
	}

	public void SetChallengeRestHandle(Action handle)
	{
		m_ChallengeRestHandle = handle;
		SyncUIData();
	}

	public void SetChallengeTriggerInteractionHandle(Action handle)
	{
		m_ChallengeTriggerInteractionHandle = handle;
		SyncUIData();
	}

	public void SetChallengeExitInteractionHandle(Action handle)
	{
		m_ChallengeExitInteractionHandle = handle;
		SyncUIData();
	}

	public void SetConditionData(int index, EChallengeType groupType, string condition, string languageKey)
	{
		if (m_DungeonState == EChallengeState.Start || m_DungeonState == EChallengeState.Running)
		{
			if (index == 0)
			{
				index = m_ChallengeTargetDict.Count;
			}
			if (!m_ChallengeTargetDict.ContainsKey(index))
			{
				int condId = CreateWorldCondition(condition, languageKey);
				IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
				TargetData value = new TargetData
				{
					index = index,
					condId = condId,
					state = EChallengeState.Running,
					groupType = groupType,
					content = cond.ShowMsg()
				};
				m_DungeonState = EChallengeState.Running;
				m_ChallengeTargetDict.Add(index, value);
				SyncUIData();
			}
		}
	}

	public void RefreshConditionData<T>(int index, T value)
	{
		if (m_ChallengeTargetDict != null && m_ChallengeTargetDict.TryGetValue(index, out var value2))
		{
			int condId = value2.condId;
			AzurWorld.ConditionMgr.GetCond(condId)?.SetVariable(value);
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

	private int CreateCondition(List<int> condition, string languageKey)
	{
		return AzurWorld.ConditionMgr.CreateCond(condition, languageKey, ConditionCallback);
	}

	private void SyncUIData()
	{
	}

	private void ConditionCallback(int id)
	{
		RefreshStatusToRunning();
		IWorldCond cond = AzurWorld.ConditionMgr.GetCond(id);
		int key = 0;
		foreach (KeyValuePair<int, TargetData> item in m_ChallengeTargetDict)
		{
			if (item.Value.condId == id)
			{
				key = item.Key;
				break;
			}
		}
		TargetData value = m_ChallengeTargetDict.get_Item(key);
		if (cond.CheckCond())
		{
			value.state = EChallengeState.Success;
			value.condId = 0;
			value.content = cond.ShowMsg();
			m_ChallengeTargetDict.set_Item(key, value);
			AzurWorld.ConditionMgr.Free(id);
		}
		else
		{
			value.content = cond.ShowMsg();
			m_ChallengeTargetDict.set_Item(key, value);
		}
		SyncUIData();
	}

	public void RefreshStatusToRunning()
	{
		Dictionary<int, TargetData> dictionary = AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Get();
		foreach (KeyValuePair<int, TargetData> item in m_ChallengeTargetDict)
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
			m_ChallengeTargetDict.set_Item(item2.Key, item2.Value);
		}
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, TargetData>, KeyValuePair<int, TargetData>>.Release(dictionary);
		if (m_DungeonState == EChallengeState.Start)
		{
			m_DungeonState = EChallengeState.Running;
		}
	}
}
