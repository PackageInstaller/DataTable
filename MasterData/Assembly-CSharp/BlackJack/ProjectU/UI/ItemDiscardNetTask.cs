using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemDiscardNetTask : NetWorkTaskBase
{
	private List<long> m_instanceId = new List<long>();

	public bool m_isDiscard;

	public ItemDiscardNetTask(long _1, bool _1)
	{
		m_instanceId.Clear();
		m_instanceId.Add(_1);
		m_isDiscard = _1;
	}

	public ItemDiscardNetTask(List<long> _1, bool _1)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(_1);
		m_isDiscard = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSetItemPreDiscardAck += OnSetItemPreDiscardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSetItemPreDiscardAck -= OnSetItemPreDiscardAck;
		}
	}

	protected void OnSetItemPreDiscardAck(int _1, IEnumerable<long> _1, bool _1)
	{
		Result = _1;
		m_instanceId = _1.ToList();
		m_isDiscard = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSetItemPreDiscardReq(m_instanceId, m_isDiscard);
	}
}
