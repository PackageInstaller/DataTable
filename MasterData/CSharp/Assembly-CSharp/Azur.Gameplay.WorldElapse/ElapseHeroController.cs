using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldElapse;

public class ElapseHeroController : ElapseControllerBase
{
	public override void OnCreate()
	{
	}

	public override void OnTranslate(EElapseTranslateEvent translate)
	{
		if (EElapseTranslateEvent.OnlyHeroAlive == translate)
		{
			TranslateHero();
		}
		if (EElapseTranslateEvent.PetCatchState == translate)
		{
			PetCatchStateChange();
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnDestroy()
	{
	}

	private void TranslateHero()
	{
	}

	private void PetCatchStateChange()
	{
		foreach (EntityHandle item in EntityManager.GetAllAliveEntity())
		{
			item.entity?.Transmit(ETransmitType.SkillUpdatePause, null);
		}
	}
}
