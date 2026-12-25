namespace BlackJack.ProjectU.UI;

public sealed class FriendAidCharacterFormationConfirmNetTask : NetWorkTaskBase
{
	private readonly string m_userId;

	private readonly int m_charId;

	public FriendAidCharacterFormationConfirmNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_charId = p2;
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

	private void OnFriendAidCharacterFormationConfirmAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
