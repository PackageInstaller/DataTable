using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneDissolveNetTask : NetWorkTaskBase
{
	public List<Rarity> m_rarityFlag = new List<Rarity>();

	public List<BagItem> m_rwd = new List<BagItem>();

	public bool m_bIncludediscard;

	public SoulStoneDissolveNetTask(List<Rarity> p1, bool p2)
	{
		m_rarityFlag.Clear();
		m_rarityFlag.AddRange(p1);
		m_bIncludediscard = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulDecompose += OnSoulDissolveAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulDecompose -= OnSoulDissolveAck;
		}
	}

	private void OnSoulDissolveAck(int p1, List<Rarity> p2, List<BagItem> p3)
	{
		Result = p1;
		m_rwd.Clear();
		if (p3 != null)
		{
			m_rwd.AddRange(p3);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulDecomposeReq(m_rarityFlag, m_bIncludediscard);
	}
}
