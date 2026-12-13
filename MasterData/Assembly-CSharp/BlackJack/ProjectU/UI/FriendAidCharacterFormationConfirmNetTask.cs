namespace BlackJack.ProjectU.UI;

public sealed class FriendAidCharacterFormationConfirmNetTask : NetWorkTaskBase
{
	private readonly string m_userId;

	private readonly int m_charId;

	public FriendAidCharacterFormationConfirmNetTask(string _1, int _1)
	{
		m_userId = _1;
		m_charId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnFriendAidCharacterFormationConfirmAck += OnFriendAidCharacterFormationConfirmAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnFriendAidCharacterFormationConfirmAck -= OnFriendAidCharacterFormationConfirmAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFriendAidCharacterFormationConfirmReq(m_userId, m_charId);
	}

	private void OnFriendAidCharacterFormationConfirmAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
