using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class KillEnemyCountCond : WorldCondBase
{
	private int m_CurValue;

	private int m_TargetValue;

	protected override ECondType OnGetCondType()
	{
		return ECondType.KillEnemyCount;
	}

	protected override void OnInit(List<int> cond)
	{
		m_CurValue = 0;
		m_TargetValue = 0;
		if (cond != null && cond.Count > 1)
		{
			m_TargetValue = cond.get_Item(1);
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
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

	private void UpdateCurValue(int newValue)
	{
		if (newValue != m_CurValue)
		{
			m_CurValue = newValue;
			NotifyConditionChange();
		}
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		if (ev != EWorldEvent.EntityAliveStateChange)
		{
			return;
		}
		ulong uUId = data.GetUlong(0);
		if (data.GetInt(1) != 1)
		{
			return;
		}
		EntityHandle monsterByUUID = EntityManager.GetMonsterByUUID(uUId);
		if (monsterByUUID != null && monsterByUUID.IsValid())
		{
			MonsterEntity entity = monsterByUUID.GetEntity<MonsterEntity>();
			if (entity != null && entity.data.campType != ECampType.Player)
			{
				UpdateCurValue(m_CurValue + 1);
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
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}
}
