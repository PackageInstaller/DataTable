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

	public SelectCardNetTask(int p1, bool p2)
	{
		m_cardPoolId = p1;
		m_isSingle = p2;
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

	private void OnCardSelectAck(int p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<BagItem> p6, List<BagItem> p7)
	{
		Stop();
		Result = p1;
		if (EventOnSelectCardAck != null)
		{
			EventOnSelectCardAck(p1, p2, p3, p4, p5, p6, p7);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSelectCard(m_cardPoolId, m_isSingle);
	}
}
