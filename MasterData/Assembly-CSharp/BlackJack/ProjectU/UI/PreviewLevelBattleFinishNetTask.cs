using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PreviewLevelBattleFinishNetTask : NetWorkTaskBase
{
	private readonly int m_cardPoolId;

	private readonly int m_levelId;

	private readonly BattleRecord m_record;

	public PreviewLevelBattleFinishInterfaceInfo FinishInfo { get; private set; }

	public PreviewLevelBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_cardPoolId = _1;
		m_levelId = _1;
		m_record = _1;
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

	private void OnBattleFinishAck(int _1, int _1, int _1, PreviewLevelBattleFinishInterfaceInfo _1)
	{
		if (m_cardPoolId == _1 && m_levelId == _1)
		{
			Result = _1;
			FinishInfo = _1;
			OnTransactionComplete();
		}
	}
}
