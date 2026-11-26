using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Condition;

public class RiderChallengeCollectCond : WorldCondBase
{
	private int m_CurCircleNum;

	private int m_CircleNumMax;

	protected override ECondType OnGetCondType()
	{
		return ECondType.RiderChallengeCollectCond;
	}

	protected override void OnInit(List<int> cond)
	{
		m_CircleNumMax = cond.get_Item(1);
		m_CurCircleNum = 0;
	}

	protected override void OnSetVariable<T>(T value)
	{
		base.OnSetVariable(value);
		if (value is int curCircleNum)
		{
			m_CurCircleNum = curCircleNum;
		}
		GetChangeCallback?.Invoke(GetId());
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
		return StringTool.Format(data.words.value, string.Empty, m_CurCircleNum, m_CircleNumMax);
	}

	protected override bool OnCheckCond()
	{
		return m_CurCircleNum >= m_CircleNumMax;
	}

	protected override void OnClear()
	{
		m_CurCircleNum = 0;
		m_CircleNumMax = 0;
	}
}
