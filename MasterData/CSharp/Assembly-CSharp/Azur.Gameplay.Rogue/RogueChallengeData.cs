using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueChallengeData : BaseRogueData
{
	public const int common_turn_id = 1000;

	private List<int> m_completeRogueIds;

	private int m_maxDifficulty_common;

	private int m_maxDifficulty_rotate;

	private ObservableObject<int> m_currentRotateId = new ObservableObject<int>(0);

	private int m_rotateEndTime;

	private RogueChallengeLevelData m_commonLevelData;

	private RogueChallengeLevelData m_rotateLevelData;

	private Dictionary<int, int> rogueSavePointDic = new Dictionary<int, int>();

	public List<int> completeRogueIds => m_completeRogueIds;

	public int maxDifficulty_common => m_maxDifficulty_common;

	public int maxDifficulty_rotate => m_maxDifficulty_rotate;

	public ObservableObject<int> currentRotateId => m_currentRotateId;

	public bool IsOnRotate => m_currentRotateId.Value > 0;

	public int rotateEndTime => m_rotateEndTime;

	public string rotateEndTimeStr => TimeUtility.LeftCountdownShow(m_rotateEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);

	public RogueChallengeLevelData CommonLevelData => m_commonLevelData;

	public RogueChallengeLevelData RotateLevelData => m_rotateLevelData;

	private void InitData()
	{
		InitCommonLevelData();
	}

	private void InitCommonLevelData()
	{
		m_commonLevelData = new RogueChallengeLevelData();
		foreach (KeyValuePair<int, TDRogueActivity> item in TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance())
		{
			TDRogueActivity value = item.Value;
			if (value.mode == 1 || value.turnId == 1000)
			{
				RogueChallengeTurnData rogueChallengeTurnData = new RogueChallengeTurnData();
				rogueChallengeTurnData.cfg = value;
				rogueChallengeTurnData.difficulty = value.difficulty;
				rogueChallengeTurnData.passed = CheckRogueTurnPassed(value.id);
				rogueChallengeTurnData.unlocked = CheckRogueTurnUnlocked(value.id);
				if (m_commonLevelData.turns == null)
				{
					m_commonLevelData.turns = new List<RogueChallengeTurnData>();
				}
				m_commonLevelData.turns.Add(rogueChallengeTurnData);
			}
		}
		m_commonLevelData.turns.Sort((RogueChallengeTurnData a, RogueChallengeTurnData b) => a.cfg.id.CompareTo(b.cfg.id));
	}

	private void RefreshTurnUnlockedState(ERogueModeType mode)
	{
		RogueChallengeLevelData rogueChallengeLevelData = null;
		switch (mode)
		{
		case ERogueModeType.Common:
			if (m_commonLevelData == null)
			{
				InitCommonLevelData();
			}
			rogueChallengeLevelData = m_commonLevelData;
			break;
		case ERogueModeType.Rotate:
			if (!IsOnRotate || m_rotateLevelData == null)
			{
				return;
			}
			rogueChallengeLevelData = m_rotateLevelData;
			break;
		}
		if (rogueChallengeLevelData == null)
		{
			return;
		}
		foreach (RogueChallengeTurnData turn in rogueChallengeLevelData.turns)
		{
			turn.unlocked = CheckRogueTurnUnlocked(turn.cfg.id);
		}
	}

	private void RefreshRotateLevelData()
	{
		if (!IsOnRotate)
		{
			m_rotateLevelData = null;
			m_maxDifficulty_rotate = 0;
			m_rotateEndTime = 0;
			return;
		}
		if (m_rotateLevelData != null && m_rotateLevelData.cfg.turnId == m_currentRotateId.Value)
		{
			RefreshTurnUnlockedState(ERogueModeType.Rotate);
			return;
		}
		m_rotateLevelData = new RogueChallengeLevelData();
		m_rotateLevelData.cfg = TDBaseTable<TDRogueTurnTable, TDRogueTurn, int>.GetData(m_currentRotateId.Value);
		m_rotateLevelData.turns = new List<RogueChallengeTurnData>();
		foreach (KeyValuePair<int, TDRogueActivity> item in TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetInstance())
		{
			TDRogueActivity value = item.Value;
			if (value.turnId == m_currentRotateId.Value)
			{
				RogueChallengeTurnData rogueChallengeTurnData = new RogueChallengeTurnData();
				rogueChallengeTurnData.cfg = value;
				rogueChallengeTurnData.difficulty = value.difficulty;
				rogueChallengeTurnData.passed = CheckRogueTurnPassed(value.id);
				rogueChallengeTurnData.unlocked = CheckRogueTurnUnlocked(value.id);
				m_rotateLevelData.turns.Add(rogueChallengeTurnData);
			}
		}
		m_rotateLevelData.turns.Sort((RogueChallengeTurnData a, RogueChallengeTurnData b) => a.cfg.id.CompareTo(b.cfg.id));
	}

	public RogueChallengeLevelData GetDataByType(ERogueModeType mode)
	{
		return mode switch
		{
			ERogueModeType.Common => CommonLevelData, 
			ERogueModeType.Rotate => RotateLevelData, 
			_ => null, 
		};
	}

	public bool CheckRogueTurnPassed(int rotateId)
	{
		if (m_completeRogueIds != null && m_completeRogueIds.Count > 0)
		{
			return m_completeRogueIds.Contains(rotateId);
		}
		return false;
	}

	public bool CheckRogueTurnUnlocked(int rotateId, bool showTips = false)
	{
		TDRogueActivity data = TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetData(rotateId);
		if (data == default(TDRogueActivity))
		{
			return false;
		}
		int prelevel = data.prelevel;
		if (prelevel == 0)
		{
			return true;
		}
		if (!CheckRogueTurnPassed(prelevel) && showTips)
		{
			TDRogueActivity data2 = TDBaseTable<TDRogueActivityTable, TDRogueActivity, int>.GetData(prelevel);
			string msg = string.Format(TDWordsTable.GetData("tips_rogue_prelevel_lock").words.value, data2.name);
			AzurWorld.PriorityQueueManager.AddNormalMsg(msg);
			return false;
		}
		string unlockCondition = data.unlockCondition;
		if (string.IsNullOrEmpty(unlockCondition))
		{
			return true;
		}
		string[] array = unlockCondition.Split('#');
		List<int> list = new List<int>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(int.Parse(array[i]));
		}
		if (!AzurWorld.ConditionMgr.CheckCond(list) && showTips)
		{
			TDCommonCondition data3 = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(list.get_Item(0));
			if (data3 != null)
			{
				string msg2 = StringTool.Format(data3.descShow.value, list.get_Item(1).ToString());
				AzurWorld.PriorityQueueManager.AddNormalMsg(msg2);
				return false;
			}
		}
		return false;
	}

	public void PopulateGlobalServerData(SCRogueGraphExtraInfoSync data)
	{
		if (data.ShouldSerializeMaxDifficultyStatic())
		{
			m_maxDifficulty_common = (int)data.maxDifficultyStatic;
		}
		if (data.ShouldSerializeMaxDifficultyRotate())
		{
			m_maxDifficulty_rotate = (int)data.maxDifficultyRotate;
		}
		if (data.ShouldSerializeTurnId())
		{
			m_currentRotateId.Value = (int)data.turnId;
		}
		if (data.ShouldSerializeEndTime())
		{
			m_rotateEndTime = (int)data.endTime;
		}
		RefreshRogueIds();
		RefreshTurnUnlockedState(ERogueModeType.Common);
		RefreshRotateLevelData();
	}

	private void RefreshRogueIds()
	{
		if (m_completeRogueIds == null)
		{
			m_completeRogueIds = new List<int>();
		}
		else
		{
			m_completeRogueIds.Clear();
		}
		if (m_commonLevelData != null)
		{
			foreach (RogueChallengeTurnData turn in m_commonLevelData.turns)
			{
				if (m_maxDifficulty_common >= turn.cfg.difficulty)
				{
					m_completeRogueIds.Add(turn.cfg.id);
				}
			}
		}
		if (m_rotateLevelData == null)
		{
			return;
		}
		foreach (RogueChallengeTurnData turn2 in m_rotateLevelData.turns)
		{
			if (m_maxDifficulty_rotate >= turn2.cfg.difficulty)
			{
				m_completeRogueIds.Add(turn2.cfg.id);
			}
		}
	}

	public int GetPassTurnNum(ERogueModeType mode)
	{
		switch (mode)
		{
		case ERogueModeType.Common:
		{
			int num2 = 0;
			{
				foreach (RogueChallengeTurnData turn in m_commonLevelData.turns)
				{
					if (m_completeRogueIds != null && m_completeRogueIds.Contains(turn.cfg.id))
					{
						num2++;
					}
				}
				return num2;
			}
		}
		case ERogueModeType.Rotate:
		{
			if (!IsOnRotate)
			{
				return 0;
			}
			int num = 0;
			{
				foreach (RogueChallengeTurnData turn2 in m_rotateLevelData.turns)
				{
					if (m_completeRogueIds != null && m_completeRogueIds.Contains(turn2.cfg.id))
					{
						num++;
					}
				}
				return num;
			}
		}
		default:
			return 0;
		}
	}

	public int GetMaxCanChallengeTurn(ERogueModeType mode)
	{
		int passTurnNum = GetPassTurnNum(mode);
		List<RogueChallengeTurnData> list = null;
		if (mode == ERogueModeType.Common)
		{
			list = m_commonLevelData.turns;
		}
		if (mode == ERogueModeType.Rotate)
		{
			list = m_rotateLevelData.turns;
		}
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		if (passTurnNum == 0)
		{
			return list.get_Item(0).cfg.difficulty;
		}
		if (passTurnNum == list.Count)
		{
			return list.get_Item(passTurnNum - 1).cfg.difficulty;
		}
		if (list.get_Item(passTurnNum + 1).unlocked)
		{
			return list.get_Item(passTurnNum).cfg.difficulty;
		}
		return list.get_Item(passTurnNum + 1).cfg.difficulty;
	}

	public bool GetPassedAllTurn(ERogueModeType mode)
	{
		int passTurnNum = GetPassTurnNum(mode);
		return mode switch
		{
			ERogueModeType.Common => passTurnNum == m_commonLevelData.turns.Count, 
			ERogueModeType.Rotate => passTurnNum == m_rotateLevelData.turns.Count, 
			_ => false, 
		};
	}

	public void PopulateSavePoint(RogueDungeonStorageDataSync data)
	{
		if (data.dungeonSummaries == null)
		{
			return;
		}
		rogueSavePointDic.Clear();
		foreach (RogueDungeonStorageSingleDataSync dungeonSummary in data.dungeonSummaries)
		{
			int mode = (int)dungeonSummary.mode;
			if (!rogueSavePointDic.ContainsKey(mode))
			{
				rogueSavePointDic.Add((int)dungeonSummary.mode, (int)dungeonSummary.summaryData.currentDifficulty);
			}
			else
			{
				rogueSavePointDic.set_Item(mode, (int)dungeonSummary.summaryData.currentDifficulty);
			}
		}
	}

	public int GetByModeSavePoint(int mode)
	{
		if (rogueSavePointDic.TryGetValue(mode, out var value))
		{
			return value;
		}
		return -1;
	}

	public override void OnReset()
	{
		m_maxDifficulty_common = 0;
		m_maxDifficulty_rotate = 0;
		m_completeRogueIds?.Clear();
		m_completeRogueIds = null;
		m_currentRotateId.Value = 0;
		m_rotateEndTime = 0;
		m_commonLevelData = null;
		m_rotateLevelData = null;
	}
}
