using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class VoucherNumQueryNetTask : NetWorkTaskBase<VoucherNumQueryNetTask>
{
	private string m_ziLongVoucherId;

	public VoucherNumQueryNetTask()
	{
		m_ziLongVoucherId = ConfigDataLoader.Instance.GetAllConfigDataVoucherInfo().FirstOrDefault().Key.ToString();
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendVoucherNumQueryReq(m_ziLongVoucherId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnVoucherRechargeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnVoucherRechargeAck -= OnAck;
	}

	private void OnAck(int p1, string p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
