using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public abstract class WorldInteractPageActionBase : WorldInteractActionBase
{
	protected string m_PanelName;

	protected int m_AnimHandleId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_PanelName = string.Empty;
		m_AnimHandleId = 0;
	}

	protected override void OnDestroy()
	{
		m_PanelName = null;
		m_AnimHandleId = 0;
		base.OnDestroy();
	}

	protected virtual void OnPageClose(EWorldEvent ev, VarList args)
	{
		if (args.GetString(0).Equals(m_PanelName))
		{
			if (m_AnimHandleId > 0)
			{
				m_TarHandle.GetEntity<WorldEntity>().StopWorldAnimation(m_AnimHandleId);
				m_AnimHandleId = 0;
			}
			UnregisterWorldEvent(ev);
		}
	}
}
