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

	public SoulStoneDissolveNetTask(List<Rarity> _1, bool _1)
	{
		m_rarityFlag.Clear();
		m_rarityFlag.AddRange(_1);
		m_bIncludediscard = _1;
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

	private void OnSoulDissolveAck(int _1, List<Rarity> _1, List<BagItem> _1)
	{
		Result = _1;
		m_rwd.Clear();
		if (_1 != null)
		{
			m_rwd.AddRange(_1);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulDecomposeReq(m_rarityFlag, m_bIncludediscard);
	}
}
