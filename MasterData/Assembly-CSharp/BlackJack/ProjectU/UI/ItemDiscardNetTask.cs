using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemDiscardNetTask : NetWorkTaskBase
{
	private List<long> m_instanceId = new List<long>();

	public bool m_isDiscard;

	public ItemDiscardNetTask(long p1, bool p2)
	{
		m_instanceId.Clear();
		m_instanceId.Add(p1);
		m_isDiscard = p2;
	}

	public ItemDiscardNetTask(List<long> p1, bool p2)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(p1);
		m_isDiscard = p2;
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

	protected void OnSetItemPreDiscardAck(int p1, IEnumerable<long> p2, bool p3)
	{
		Result = p1;
		m_instanceId = p2.ToList();
		m_isDiscard = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSetItemPreDiscardReq(m_instanceId, m_isDiscard);
	}
}
