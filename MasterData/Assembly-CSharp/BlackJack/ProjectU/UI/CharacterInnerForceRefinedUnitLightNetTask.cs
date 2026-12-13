using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterInnerForceRefinedUnitLightNetTask : NetWorkTaskBase
{
	public int CharId { get; private set; }

	public int SlotId { get; private set; }

	public CharacterInnerForceRefinedUnitLightNetTask(int _1, int _1)
	{
		CharId = _1;
		SlotId = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnInnerForceRefinedUnitLightAck += OnInnerForceRefinedUnitLight;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnInnerForceRefinedUnitLightAck -= OnInnerForceRefinedUnitLight;
		}
	}

	private void OnInnerForceRefinedUnitLight(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendInnerForceRefinedUnitLightReq(CharId, SlotId);
	}
}
