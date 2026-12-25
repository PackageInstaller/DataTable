using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankDetailQueryNetTask : NetWorkTaskBase<SixXuanXuRankDetailQueryNetTask>
{
	private readonly int m_entryId;

	private readonly string m_userId;

	public SixXuanXuRankDetailInfo DetailInfo { get; private set; }

	public SixXuanXuRankDetailQueryNetTask(int p1, string p2)
	{
		m_entryId = p1;
		m_userId = p2;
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

	private void OnSixXuanXuRankDetailQueryAck(int p1, int p2, string p3, SixXuanXuRankDetailInfo p4)
	{
		if (p2 == m_entryId && !(p3 != m_userId))
		{
			Result = p1;
			DetailInfo = p4;
			OnTransactionComplete();
		}
	}
}
