using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneMergeNetTask : NetWorkTaskBase
{
	private long m_instanceId;

	private long m_matId;

	private bool m_usecommon;

	public SoulStoneMergeNetTask(long p1, long p2, bool p3)
	{
		m_instanceId = p1;
		m_matId = p2;
		m_usecommon = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	private void OnSoulStoneMerge(int p1, long p2, long p3, bool p4)
	{
		Result = p1;
		m_instanceId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulStoneAddExp(m_instanceId, new List<long>(), new List<BagItem>());
	}
}
