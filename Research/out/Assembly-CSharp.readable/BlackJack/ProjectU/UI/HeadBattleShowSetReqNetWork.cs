using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HeadBattleShowSetReqNetWork : NetWorkTaskBase<HeadBattleShowSetReqNetWork>
{
	private int m_portraitId;

	public HeadBattleShowSetReqNetWork(int p1)
	{
		m_portraitId = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		bool flag2 = GameStaticVar.playerContext.SendHeadBattleShowSetReq(m_portraitId);
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHeadBattleShowSetAck += OnHeadBattleShowSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHeadBattleShowSetAck -= OnHeadBattleShowSetAck;
	}

	private void OnHeadBattleShowSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
