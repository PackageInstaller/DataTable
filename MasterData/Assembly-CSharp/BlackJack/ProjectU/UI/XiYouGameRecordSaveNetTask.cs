using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouGameRecordSaveNetTask : NetWorkTaskBase
{
	private int m_recordId;

	public XiYouGameRecordSaveNetTask(int _1)
	{
		m_recordId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouGameRecordSaveReq(m_recordId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouGameRecordSaveAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouGameRecordSaveAck -= OnAck;
	}

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
