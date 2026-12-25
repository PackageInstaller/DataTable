using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PreviewLevelBattleFinishNetTask : NetWorkTaskBase
{
	private readonly int m_cardPoolId;

	private readonly int m_levelId;

	private readonly BattleRecord m_record;

	public PreviewLevelBattleFinishInterfaceInfo FinishInfo { get; private set; }

	public PreviewLevelBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_cardPoolId = p1;
		m_levelId = p2;
		m_record = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPreviewLevelBattleFinishReq(m_cardPoolId, m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPreviewLevelBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPreviewLevelBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, int p2, int p3, PreviewLevelBattleFinishInterfaceInfo p4)
	{
		if (m_cardPoolId == p2 && m_levelId == p3)
		{
			Result = p1;
			FinishInfo = p4;
			OnTransactionComplete();
		}
	}
}
