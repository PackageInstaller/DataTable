using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterInnerForceRefinedStartNetTask : NetWorkTaskBase
{
	public int CharId { get; private set; }

	public CharacterInnerForceRefinedStartNetTask(int _1)
	{
		CharId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnInnerForceRefinedStartAck += OnInnerForceRefinedStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnInnerForceRefinedStartAck -= OnInnerForceRefinedStart;
		}
	}

	private void OnInnerForceRefinedStart(int _1, int _1, InnerForceRefinedInfo _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendInnerForceRefinedStartReq(CharId);
	}
}
