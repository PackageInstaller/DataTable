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

	public RiftSectionStartNetTask(int _1)
	{
		m_sectionId = _1;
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

	private void OnRiftSectionStartAck(int _1, int _1, BattleBeginInfo _1, List<BagItem> _1)
	{
		Result = _1;
		m_sectionId = _1;
		m_battleBeginInfo = _1;
		m_bagItems = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftSectionStartReq(m_sectionId);
	}
}
