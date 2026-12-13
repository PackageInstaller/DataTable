using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectCardSetWishNetTask : NetWorkTaskBase
{
	public int m_iPoolID;

	public List<int> m_LstHeroID = new List<int>();

	public SelectCardSetWishNetTask(int _1, List<int> _1)
	{
		m_iPoolID = _1;
		m_LstHeroID.Clear();
		m_LstHeroID.AddRange(_1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCardPoolCustomSet += OnCardPoolWishSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCardPoolCustomSet -= OnCardPoolWishSetAck;
		}
	}

	private void OnCardPoolWishSetAck(int _1, int _1, IEnumerable<int> _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCardPoolCustomSetReq(m_iPoolID, m_LstHeroID);
	}
}
