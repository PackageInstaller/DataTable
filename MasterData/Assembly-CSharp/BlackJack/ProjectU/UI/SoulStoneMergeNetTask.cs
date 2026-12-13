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

	public SoulStoneMergeNetTask(long _1, long _1, bool _1)
	{
		m_instanceId = _1;
		m_matId = _1;
		m_usecommon = _1;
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

	private void OnSoulStoneMerge(int _1, long _1, long _1, bool _1)
	{
		Result = _1;
		m_instanceId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulStoneAddExp(m_instanceId, new List<long>(), new List<BagItem>());
	}
}
