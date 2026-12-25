using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class RiftSectionStartNetTask : NetWorkTaskBase
{
	private int m_sectionId;

	private BattleBeginInfo m_battleBeginInfo;

	private List<BagItem> m_bagItems;

	public List<BagItem> Rewards => m_bagItems;

	public RiftSectionStartNetTask(int p1)
	{
		m_sectionId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftSectionStartAck += OnRiftSectionStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftSectionStartAck -= OnRiftSectionStartAck;
		}
	}

	private void OnRiftSectionStartAck(int p1, int p2, BattleBeginInfo p3, List<BagItem> p4)
	{
		Result = p1;
		m_sectionId = p2;
		m_battleBeginInfo = p3;
		m_bagItems = p4;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftSectionStartReq(m_sectionId);
	}
}
