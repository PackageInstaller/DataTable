using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SelectBuffProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessSelectBuff actionProcessSelectBuff))
		{
			End();
			return;
		}
		bool flag = false;
		int replayRecordTotalChoiceCount = GetReplayRecordTotalChoiceCount();
		if (BattleStaticVar.dialogSelectIndex >= replayRecordTotalChoiceCount)
		{
			flag = true;
		}
		BattleStaticVar.dialogSelectIndex++;
		if (flag)
		{
			BattleLocalManager.Instance.IsReplaying = false;
		}
		else if (isInstant || Singleton<BattleManager>.Instance.NeedSkipPopup)
		{
			End();
			return;
		}
		BattleCTriditionalStyleBufSelectUITask.StartTask(null, actionProcessSelectBuff.m_isLevelUp, actionProcessSelectBuff.m_level, actionProcessSelectBuff.m_bufList, OnSelectBufEnd);
	}

	protected void OnSelectBufEnd(int p1)
	{
		Singleton<BattleManager>.Instance.mainBattle._0024zXA(0, p1, 1);
		End();
	}

	private BattleRecord GetReplayRecord()
	{
		BattleBase curBattle = Singleton<BattleManager>.Instance.curBattle;
		if (curBattle != null && curBattle._0024zDd() != null)
		{
			return curBattle._0024zDd()._0024add();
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
}
