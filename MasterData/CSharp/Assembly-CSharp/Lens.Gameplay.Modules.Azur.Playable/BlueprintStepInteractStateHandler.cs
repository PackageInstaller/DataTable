using System;
using Azur.Gameplay.World.WorldInteract;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class BlueprintStepInteractStateHandler : BaseInteractStateHandler
{
	private Action m_OnEndAction;

	protected override string GetOverrideParam()
	{
		return "";
	}

	protected override void OnInteractAdd(WorldInteractObject interact)
	{
		base.OnInteractAdd(interact);
		interact.SetInteractionAction(OnClickInteractBtn);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_OnEndAction = null;
	}

	public void Init(Action OnEnd)
	{
		m_OnEndAction = OnEnd;
	}

	private void OnClickInteractBtn()
	{
		Action onEndAction = m_OnEndAction;
		m_OnEndAction = null;
		Owner.RemoveInteract(ConfigID);
		onEndAction?.Invoke();
	}
}
