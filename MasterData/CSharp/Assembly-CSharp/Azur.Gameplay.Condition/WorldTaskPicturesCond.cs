using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Condition;

public class WorldTaskPicturesCond : WorldCondBase
{
	private bool m_IsSuccess;

	protected override ECondType OnGetCondType()
	{
		return ECondType.TaskPicturesCond;
	}

	protected override void OnInit(List<int> cond)
	{
		m_IsSuccess = false;
	}

	protected override void OnSetVariable<T>(T value)
	{
		if (value is bool isSuccess)
		{
			m_IsSuccess = isSuccess;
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
		return data.words.value;
	}

	protected override bool OnCheckCond()
	{
		return m_IsSuccess;
	}

	protected override void OnClear()
	{
		m_IsSuccess = false;
	}
}
