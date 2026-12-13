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

	public NewBossChallengeFormationSetNetTask(int _1, bool _1, bool _1, List<int> _1)
	{
		m_levelId = _1;
		m_isEquip = _1;
		m_isReset = _1;
		m_charIds = ((_1 == null) ? EnumerableEmptyRefs.EmptyListInts : _1);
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

	protected void OnBossChallengeExFormationSetAck(int _1, int _1, bool _1, List<int> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExFormationSetReq(m_levelId, m_isEquip, m_isReset, m_charIds);
	}
}
