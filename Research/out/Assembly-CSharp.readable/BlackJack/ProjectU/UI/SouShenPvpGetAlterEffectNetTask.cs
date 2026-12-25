using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpGetAlterEffectNetTask : NetWorkTaskBase
{
	public SouShenPVPAlterEffectInfo EffectInfo { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenPVPAlterEffectReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenPvPAlterEffectAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenPvPAlterEffectAck -= OnAck;
	}

	private void OnAck(int p1, SouShenPVPAlterEffectInfo p2)
	{
		Result = p1;
		EffectInfo = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
