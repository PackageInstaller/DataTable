using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DunHuangShareMuralNetTask : NetWorkTaskBase
{
	private int m_bigMuralId;

	public DunHuangShareMuralNetTask(int p1)
	{
		m_bigMuralId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDunHuangMuralShareAck += OnDunHuangShareMuralAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDunHuangMuralShareAck -= OnDunHuangShareMuralAck;
		}
	}

	protected void OnDunHuangShareMuralAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDunHuangMuralShareReq(m_bigMuralId);
	}
}
