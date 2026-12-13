using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectCardNetTask : NetWorkTaskBase
{
	private int m_cardPoolId;

	private bool m_isSingle;

	public event Action<int, int, bool, List<BagItem>, List<BagItem>, List<BagItem>, List<BagItem>> EventOnSelectCardAck;

	public SelectCardNetTask(int _1, bool _1)
	{
		m_cardPoolId = _1;
		m_isSingle = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSelectCard += OnCardSelectAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSelectCard -= OnCardSelectAck;
		}
	}

	private void OnCardSelectAck(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1)
	{
		Stop();
		Result = _1;
		if (EventOnSelectCardAck != null)
		{
			EventOnSelectCardAck(_1, _1, _1, _1, _1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSelectCard(m_cardPoolId, m_isSingle);
	}
}
