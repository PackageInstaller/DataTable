using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.World.WorldInteract;

public class AbbysAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700))
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		PageAbbysMainOptions pageAbbysMainOptions = ClassManager.Get<PageAbbysMainOptions>();
		pageAbbysMainOptions.abbysMode = AbyssModeType.AbyssModeNull;
		pageAbbysMainOptions.playStar1Anim = true;
		if ((uint)(reason - 1) <= 1u)
		{
			UIManager.Open("pageAbbysMain", pageAbbysMainOptions);
		}
	}
}
