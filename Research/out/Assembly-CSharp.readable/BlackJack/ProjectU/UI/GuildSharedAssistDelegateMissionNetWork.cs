using BlackJack.BJFramework.Runtime;

namespace BlackJack.ProjectU.UI;

public class GuildSharedAssistDelegateMissionNetWork : NetWorkTaskBase
{
	public GuildSharedAssistDelegateMissionNetWork()
		: base(0f, p2: false, p3: false)
	{
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		_ = GameManager.Instance.PlayerContext;
		return result;
	}
}
