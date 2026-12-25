using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterRedPointCharSetupUpdateReqNetTask : NetWorkTaskBase<CharacterRedPointCharSetupUpdateReqNetTask>
{
	private RedPointCharSetUpInfo m_info;

	public CharacterRedPointCharSetupUpdateReqNetTask(RedPointCharSetUpInfo p1)
	{
		m_info = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnRedPointCharSetupUpdateAck += OnRedPointCharSetupUpdateAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnRedPointCharSetupUpdateAck -= OnRedPointCharSetupUpdateAck;
	}

	private void OnRedPointCharSetupUpdateAck(int p1)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendRedPointCharSetupUpdateReq(m_info);
	}
}
