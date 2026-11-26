using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class MultiPlayerAction : WorldInteractActionBase
{
	private uint m_PlayerId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		uint.TryParse(Data.overrideParam, out m_PlayerId);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			OnOpenSocialUI();
		}
	}

	private void OnOpenSocialUI()
	{
		if (m_PlayerId != 0)
		{
			PageMultipleQuickRouletteOptions pageMultipleQuickRouletteOptions = ClassManager.Get<PageMultipleQuickRouletteOptions>();
			pageMultipleQuickRouletteOptions.playerId = m_PlayerId;
			if (InputManager.IsEnableGamePad)
			{
				RouletteSwitcherParams rouletteSwitcherParams = ClassManager.Get<RouletteSwitcherParams>();
				rouletteSwitcherParams.RouletteOptions = new Dictionary<string, UIOptions>
				{
					{ "PageMultipleQuickRoulette", pageMultipleQuickRouletteOptions },
					{ "pageSocialQuickRoulette", null }
				};
				rouletteSwitcherParams.SelectedRouletteIdx = 0;
				rouletteSwitcherParams.LeaveType = ERouletteSwitcherLeaveType.CommonBack;
				UIManager.Open<PageControllerRouletteSwitcher>(rouletteSwitcherParams);
			}
			else
			{
				UIManager.Open<PageMultipleQuickRoulette>(pageMultipleQuickRouletteOptions);
			}
		}
	}
}
