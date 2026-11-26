using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.ScreenGuide;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class OculusAction : WorldInteractActionBase
{
	private int m_ScreenUIEntityId;

	private int m_ScreenGuideId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnDestroy()
	{
		HideScreenGuide();
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
			ShowScreenGuide();
			break;
		case WorldInteractActionInvoker.InteractReason.BtnClick:
			UIManager.Open<PageAstraxiom>();
			break;
		case WorldInteractActionInvoker.InteractReason.Leave:
			HideScreenGuide();
			break;
		}
	}

	private void ShowScreenGuide()
	{
		if (m_ScreenGuideId != 0)
		{
			return;
		}
		int num = (Host?.GetWorldEntity())?.worldData.worldMapId ?? 0;
		if (num != 0)
		{
			ScreenGuideBaseItem screenGuideBaseItem = AzurWorld.ScreenGuideMgr.AddGuideItem(EScreenGuideLogicType.WorldIDTarget, VarList.Get() < num);
			if (screenGuideBaseItem != null)
			{
				m_ScreenGuideId = screenGuideBaseItem.ID;
			}
		}
	}

	private void HideScreenGuide()
	{
		if (m_ScreenGuideId != 0)
		{
			AzurWorld.ScreenGuideMgr.RemoveItem(m_ScreenGuideId);
			m_ScreenGuideId = 0;
		}
	}

	public override void OnUIBtnShow(bool canTrigger, WorldInteractData data)
	{
		base.OnUIBtnShow(canTrigger, data);
		if (canTrigger)
		{
			ShowScreenGuide();
		}
		else
		{
			HideScreenGuide();
		}
	}
}
