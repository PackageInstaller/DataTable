using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterBatchExpNetTask : NetWorkTaskBase
{
	private int m_charId;

	private List<BagItem> m_items = new List<BagItem>();

	public int CharId => m_charId;

	public CharacterBatchExpNetTask(int _1, List<BagItem> _1)
	{
		m_charId = _1;
		m_items.Clear();
		m_items.AddRange(_1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterBatchEatExp += OnCharacterBatchEatExp;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterBatchEatExp -= OnCharacterBatchEatExp;
		}
	}

	private void OnCharacterBatchEatExp(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_charId = _1;
		m_items = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterBatchEatExp(m_charId, m_items);
	}
}
