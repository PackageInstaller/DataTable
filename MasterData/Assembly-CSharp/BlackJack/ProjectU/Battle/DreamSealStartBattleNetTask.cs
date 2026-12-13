using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class DreamSealStartBattleNetTask : NetWorkTaskBase
{
	private readonly int m_levelID;

	public DreamSealStartBattleNetTask(int _1)
	{
		m_levelID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHalloweenBattleStart += OnRecBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHalloweenBattleStart -= OnRecBattleStart;
		}
	}

	private void OnRecBattleStart(int _1, int _1)
	{
		Stop();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHalloweenBattleStartReq(m_levelID);
	}
}
