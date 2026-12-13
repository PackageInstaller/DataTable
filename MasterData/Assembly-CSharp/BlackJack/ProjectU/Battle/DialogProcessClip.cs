using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class DialogProcessClip : ProcessClip
{
	private List<int> m_dialogIdList = new List<int>();

	public int DialogId { get; set; }

	public int DialogType { get; set; }

	protected override void OnStartClip()
	{
		bool flag = false;
		bool flag2 = IsSelectionDialog(DialogId);
		if (flag2)
		{
			int replayRecordTotalChoiceCount = GetReplayRecordTotalChoiceCount();
			if (BattleStaticVar.dialogSelectIndex >= replayRecordTotalChoiceCount)
			{
				flag = true;
			}
			BattleStaticVar.dialogSelectIndex++;
		}
		if (flag)
		{
			BattleLocalManager.Instance.IsReplaying = false;
		}
		else if (isInstant || Singleton<BattleManager>.Instance.NeedSkipPopup || (Singleton<BattleManager>.Instance.IsActiveContinuousBattle && !flag2))
		{
			End();
			return;
		}
		DialogUITask.StartDialogUITask(DialogId, DialogCallType.Normal, OnDialogEnd);
	}

	protected void OnDialogEnd(int _1)
	{
		End();
	}

	private BattleRecord GetReplayRecord()
	{
		BattleBase curBattle = Singleton<BattleManager>.Instance.curBattle;
		if (curBattle != null && curBattle._0024vyC() != null)
		{
			return curBattle._0024vyC()._0024xxC();
		}
		return null;
	}

	private int GetReplayRecordTotalChoiceCount()
	{
		int num = 0;
		BattleRecord replayRecord = GetReplayRecord();
		if (replayRecord != null)
		{
			foreach (FightCmd fightCmd in replayRecord.m_fightCmdList)
			{
				if (fightCmd.m_cmdType == FightCmdType.Choose)
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool IsSelectionDialog(int _1)
	{
		ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1);
		while (configDataDialogueInfo != null && !m_dialogIdList.Contains(configDataDialogueInfo.ID))
		{
			m_dialogIdList.Add(configDataDialogueInfo.ID);
			if (configDataDialogueInfo.ChooseItemList.Count > 0)
			{
				return true;
			}
			configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataDialogueInfo.NextID);
		}
		m_dialogIdList.Clear();
		return false;
	}
}
