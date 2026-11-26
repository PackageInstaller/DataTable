using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroLeaveAction : EntityAction
{
	public override void OnEnter()
	{
		base.OnEnter();
		using SwitchHeroBehaviorArgs switchHeroBehaviorArgs = ClassManager.Get<SwitchHeroBehaviorArgs>();
		switchHeroBehaviorArgs.isOpen = true;
		m_entity.entity.Transmit(ETransmitType.SwitchHeroBehavior, switchHeroBehaviorArgs);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
