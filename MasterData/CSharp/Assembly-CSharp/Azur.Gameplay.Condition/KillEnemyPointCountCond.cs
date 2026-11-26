using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class KillEnemyPointCountCond : WorldCondBase
{
	private int m_CurValue;

	private int m_TargetValue;

	protected override ECondType OnGetCondType()
	{
		return ECondType.KillEnemyPointCount;
	}

	protected override void OnInit(List<int> cond)
	{
		m_CurValue = 0;
		m_TargetValue = 0;
		if (cond != null && cond.Count > 1)
		{
			m_TargetValue = cond.get_Item(1);
		}
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.ChallengeProgressUpdated, OnProgressUpdated);
	}

	protected override void OnSetVariable<T>(T value)
	{
		if (value is int newValue)
		{
			UpdateCurValue(newValue);
		}
		else if (value is long num)
		{
			UpdateCurValue((int)num);
		}
	}

	private void OnProgressUpdated(ERogueEvent eventId, VarList args)
	{
		if (eventId == ERogueEvent.ChallengeProgressUpdated && args.GetInt(0) == 2900)
		{
			int newValue = (int)args.GetLong(1);
			UpdateCurValue(newValue);
		}
	}

	private void UpdateCurValue(int newValue)
	{
		if (newValue != m_CurValue)
		{
			int curValue = m_CurValue;
			m_CurValue = newValue;
			if (curValue < m_TargetValue)
			{
				NotifyConditionChange();
			}
		}
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(GetLanguageKey()))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(GetLanguageKey());
		if (data == null)
		{
			return string.Empty;
		}
		return StringTool.Format(data.words.value, m_CurValue, m_TargetValue);
	}

	protected override bool OnCheckCond()
	{
		if (m_TargetValue > 0)
		{
			return m_CurValue >= m_TargetValue;
		}
		return false;
	}

	protected override void OnClear()
	{
		m_CurValue = 0;
		m_TargetValue = 0;
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.ChallengeProgressUpdated, OnProgressUpdated);
	}
}
