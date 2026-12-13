using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterRedPointCharSetupUpdateReqNetTask : NetWorkTaskBase<CharacterRedPointCharSetupUpdateReqNetTask>
{
	private RedPointCharSetUpInfo m_info;

	public CharacterRedPointCharSetupUpdateReqNetTask(RedPointCharSetUpInfo _1)
	{
		m_info = _1;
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

	private void OnRedPointCharSetupUpdateAck(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendRedPointCharSetupUpdateReq(m_info);
	}
}
