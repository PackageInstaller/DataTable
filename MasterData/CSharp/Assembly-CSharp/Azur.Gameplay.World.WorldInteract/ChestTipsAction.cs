using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class ChestTipsAction : WorldInteractActionBase
{
	private int m_EntityId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	public override void OnInteractEnabledChanged(bool enabled)
	{
		if (!enabled)
		{
			HideScreenUI();
		}
	}

	protected override void OnDestroy()
	{
		HideScreenUI();
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (Host.GetWorldEntity() == null)
		{
			return;
		}
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
		{
			EntityHandle entityHandle = Host.GetEntityHandle();
			if (entityHandle != null)
			{
				m_EntityId = AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Common);
			}
			break;
		}
		case WorldInteractActionInvoker.InteractReason.Leave:
			HideScreenUI();
			break;
		}
	}

	private void HideScreenUI()
	{
		if (m_EntityId != 0)
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_EntityId);
			m_EntityId = 0;
		}
	}
}
