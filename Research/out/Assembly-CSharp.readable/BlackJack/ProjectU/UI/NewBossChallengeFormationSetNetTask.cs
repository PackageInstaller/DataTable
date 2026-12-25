using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeFormationSetNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private bool m_isEquip;

	private bool m_isReset;

	private List<int> m_charIds;

	public NewBossChallengeFormationSetNetTask(int p1, bool p2, bool p3, List<int> p4)
	{
		m_levelId = p1;
		m_isEquip = p2;
		m_isReset = p3;
		m_charIds = ((p4 == null) ? EnumerableEmptyRefs.EmptyListInts : p4);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExFormationSetAck += OnBossChallengeExFormationSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExFormationSetAck -= OnBossChallengeExFormationSetAck;
		}
	}

	protected void OnBossChallengeExFormationSetAck(int p1, int p2, bool p3, List<int> p4)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExFormationSetReq(m_levelId, m_isEquip, m_isReset, m_charIds);
	}
}
