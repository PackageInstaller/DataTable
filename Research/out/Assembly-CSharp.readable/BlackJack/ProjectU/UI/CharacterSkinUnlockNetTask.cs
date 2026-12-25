namespace BlackJack.ProjectU.UI;

public class CharacterSkinUnlockNetTask : NetWorkTaskBase<CharacterSkinUnlockNetTask>
{
	private readonly int m_charId;

	private readonly int m_skinId;

	public CharacterSkinUnlockNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_skinId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharSkinUnlock(m_charId, m_skinId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterSkinUnlockAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCharacterSkinUnlockAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
