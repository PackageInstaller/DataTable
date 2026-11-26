using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Condition;

public class DungeonTimeLimitedCond : WorldCondBase
{
	private int m_LimitedTime;

	private float m_CurrentTime;

	private bool m_IsSatisfy;

	private List<int> m_CondList;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonTimeLimited;
	}

	protected override void OnInit(List<int> cond)
	{
		m_LimitedTime = cond.get_Item(1);
		m_CurrentTime = 0f;
		m_NeedUpdate = true;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerUpdate, OnTimerUpdate);
	}

	private void OnTimerUpdate(EWorldEvent eventId, VarList args)
	{
		if (eventId == EWorldEvent.OnCommonDungeonTimerUpdate)
		{
			long num = args.GetLong(0);
			m_CurrentTime = num / 1000;
			if (m_CurrentTime >= (float)m_LimitedTime)
			{
				m_IsSatisfy = true;
				GetChangeCallback?.Invoke(GetId());
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentTime >= (float)m_LimitedTime;
	}

	protected override void OnUpdate(float deltaTime)
	{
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
		return StringTool.Format(data.words.value, m_LimitedTime);
	}

	protected override void OnClear()
	{
		m_LimitedTime = 0;
		m_CurrentTime = 0f;
		m_NeedUpdate = false;
		m_IsSatisfy = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerUpdate, OnTimerUpdate);
	}
}
