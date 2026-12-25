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

	public CharacterBatchExpNetTask(int p1, List<BagItem> p2)
	{
		m_charId = p1;
		m_items.Clear();
		m_items.AddRange(p2);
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

	private void OnCharacterBatchEatExp(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_charId = p2;
		m_items = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterBatchEatExp(m_charId, m_items);
	}
}
