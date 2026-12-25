using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterInnerForceRefinedOneClickStartNetTask : NetWorkTaskBase<CharacterInnerForceRefinedOneClickStartNetTask>
{
	public int CharId { get; private set; }

	public int Count { get; private set; }

	public CharacterInnerForceRefinedOneClickStartNetTask(int p1, int p2)
	{
		CharId = p1;
		Count = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnInnerForceRefinedOneClickAck += OnInnerForceRefinedStart;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnInnerForceRefinedOneClickAck -= OnInnerForceRefinedStart;
	}

	private void OnInnerForceRefinedStart(int p1)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendInnerForceRefinedOneClickReq(CharId, Count);
	}
}
