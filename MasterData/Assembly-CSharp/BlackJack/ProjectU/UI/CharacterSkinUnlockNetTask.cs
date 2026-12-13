namespace BlackJack.ProjectU.UI;

public class CharacterSkinUnlockNetTask : NetWorkTaskBase<CharacterSkinUnlockNetTask>
{
	private readonly int m_charId;

	private readonly int m_skinId;

	public CharacterSkinUnlockNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_skinId = _1;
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

	private void OnAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
