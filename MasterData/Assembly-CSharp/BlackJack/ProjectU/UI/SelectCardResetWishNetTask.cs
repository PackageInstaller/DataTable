using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectCardResetWishNetTask : NetWorkTaskBase
{
	public int m_iPoolID;

	public SelectCardResetWishNetTask(int p1)
	{
		m_iPoolID = p1;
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

	private void OnCardPoolWishResetAck(int p1, int p2)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCardPoolCustomResetReq(m_iPoolID);
	}
}
