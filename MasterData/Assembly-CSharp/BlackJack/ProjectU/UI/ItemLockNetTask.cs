using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemLockNetTask : NetWorkTaskBase
{
	private List<long> m_instanceId = new List<long>();

	private bool m_isLock;

	public ItemLockNetTask(long _1, bool _1)
	{
		m_instanceId.Clear();
		m_instanceId.Add(_1);
		m_isLock = _1;
	}

	public ItemLockNetTask(List<long> _1, bool _1)
	{
		m_instanceId.Clear();
		m_instanceId.AddRange(_1);
		m_isLock = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnLockItemAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLockItemAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, IEnumerable<long> _1)
	{
		Result = _1;
		m_instanceId = _1.ToList();
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendLockItem(m_instanceId, m_isLock);
	}
}
