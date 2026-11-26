using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Condition;

public class SuYaHuaMonsterGroupCond : WorldCondBase
{
	private int m_MaxCount;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.SuYaHuaKillMonsterGroup;
	}

	protected override void OnInit(List<int> cond)
	{
		m_MaxCount = cond.SafeGetData(1);
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount >= m_MaxCount;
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
		return StringTool.Format(data.words.value, string.Empty, m_CurrentCount, m_MaxCount);
	}

	protected override void OnSetVariable<T>(T value)
	{
		if (value is BBParameter<int> bBParameter)
		{
			m_CurrentCount = bBParameter.value;
			CheckFunc();
		}
		if (value is int currentCount)
		{
			m_CurrentCount = currentCount;
			CheckFunc();
		}
	}

	private void CheckFunc()
	{
		GetChangeCallback?.Invoke(GetId());
	}

	protected override void OnClear()
	{
		m_CurrentCount = 0;
		m_MaxCount = 0;
	}
}
