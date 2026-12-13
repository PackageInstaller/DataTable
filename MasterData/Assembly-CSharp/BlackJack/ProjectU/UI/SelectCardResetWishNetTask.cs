using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectCardResetWishNetTask : NetWorkTaskBase
{
	public int m_iPoolID;

	public SelectCardResetWishNetTask(int _1)
	{
		m_iPoolID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCardPoolCustomReset += OnCardPoolWishResetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCardPoolCustomReset -= OnCardPoolWishResetAck;
		}
	}

	private void OnCardPoolWishResetAck(int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCardPoolCustomResetReq(m_iPoolID);
	}
}
