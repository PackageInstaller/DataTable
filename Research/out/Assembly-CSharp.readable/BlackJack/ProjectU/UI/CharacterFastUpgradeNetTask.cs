using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CharacterFastUpgradeNetTask : NetWorkTaskBase<CharacterFastUpgradeNetTask>
{
	private int m_charId;

	private int m_level;

	public CharacterFastUpgradeNetTask(int p1, int p2)
	{
		m_autoRetry = false;
		m_charId = p1;
		m_level = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharacterFastUpgradeAck += OnCharacterFastUpgradeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharacterFastUpgradeAck -= OnCharacterFastUpgradeAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCharacterFastUpgradeReq(m_charId, m_level);
	}

	protected void OnCharacterFastUpgradeAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
