using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankDetailQueryNetTask : NetWorkTaskBase<SixXuanXuRankDetailQueryNetTask>
{
	private readonly int m_entryId;

	private readonly string m_userId;

	public SixXuanXuRankDetailInfo DetailInfo { get; private set; }

	public SixXuanXuRankDetailQueryNetTask(int _1, string _1)
	{
		m_entryId = _1;
		m_userId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSixXuanXuRankDetailQueryAck += OnSixXuanXuRankDetailQueryAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSixXuanXuRankDetailQueryAck -= OnSixXuanXuRankDetailQueryAck;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		return GameStaticVar.playerContext.SendSixXuanXuRankDetailQueryReq(m_entryId, m_userId) & flag;
	}

	private void OnSixXuanXuRankDetailQueryAck(int _1, int _1, string _1, SixXuanXuRankDetailInfo _1)
	{
		if (_1 == m_entryId && !(_1 != m_userId))
		{
			Result = _1;
			DetailInfo = _1;
			OnTransactionComplete();
		}
	}
}
