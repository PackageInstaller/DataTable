using System.Collections.Generic;
using Azur.Gameplay.Core.Play;

namespace Azur.Gameplay.Modules.AzurSystem;

public class UICommonDataManager : BasePlay
{
	private Dictionary<string, bool> m_CommonTipShowNoMoreRecord;

	public Dictionary<string, bool> CommonTipShowNoMoreRecord
	{
		get
		{
			if (m_CommonTipShowNoMoreRecord == null)
			{
				m_CommonTipShowNoMoreRecord = new Dictionary<string, bool>();
			}
			return m_CommonTipShowNoMoreRecord;
		}
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_CommonTipShowNoMoreRecord?.Clear();
		m_CommonTipShowNoMoreRecord = null;
	}
}
