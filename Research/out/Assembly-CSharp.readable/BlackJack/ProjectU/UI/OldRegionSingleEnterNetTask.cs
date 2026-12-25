using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OldRegionSingleEnterNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public OldRegionSingleEnterNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnOldRegionBattleStartAck += OnOldRegionBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOldRegionBattleStartAck -= OnOldRegionBattleStartAck;
		}
	}

	protected void OnOldRegionBattleStartAck(int p1, int p2)
	{
		Result = p1;
		m_levelId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendOldRegionBattleStartReq(m_levelId);
	}
}
