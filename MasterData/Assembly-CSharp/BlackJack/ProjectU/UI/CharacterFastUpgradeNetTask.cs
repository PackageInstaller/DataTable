using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CharacterFastUpgradeNetTask : NetWorkTaskBase<CharacterFastUpgradeNetTask>
{
	private int m_charId;

	private int m_level;

	public CharacterFastUpgradeNetTask(int _1, int _1)
	{
		m_autoRetry = false;
		m_charId = _1;
		m_level = _1;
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

	protected void OnCharacterFastUpgradeAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
