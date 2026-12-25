namespace BlackJack.ProjectU.UI;

public class FriendAidCharacterFormationCancelNetTask : NetWorkTaskBase<FriendAidCharacterFormationCancelNetTask>
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnFriendAidCharacterFormationCancelAck += OnFriendAidCharacterFormationCancelAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnFriendAidCharacterFormationCancelAck -= OnFriendAidCharacterFormationCancelAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFriendAidCharacterFormationCancelReq();
	}

	private void OnFriendAidCharacterFormationCancelAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
