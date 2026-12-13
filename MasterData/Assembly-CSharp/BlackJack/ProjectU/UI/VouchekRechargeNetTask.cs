using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class VouchekRechargeNetTask : NetWorkTaskBase
{
	public GameDoPay.PDSDKGood m_skdgoodInfo;

	public string m_sdkerror;

	public string m_commodityID;

	private string m_customParam;

	public VouchekRechargeNetTask(GameDoPay.PDSDKGood _1, string _1, string _1 = "")
	{
		m_skdgoodInfo = _1;
		m_autoRetry = false;
		m_commodityID = _1;
		m_customParam = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnVoucherRechargeAck += OnVoucherRechargeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnVoucherRechargeAck -= OnVoucherRechargeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendVoucherRechargeReq(m_skdgoodInfo.m_voucherItemID, m_commodityID, m_skdgoodInfo.m_registerID, (long)m_skdgoodInfo.m_price * 10, m_customParam);
	}

	protected void OnVoucherRechargeAck(int _1, string _1)
	{
		Result = _1;
		m_sdkerror = _1;
		Stop();
	}
}
