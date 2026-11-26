using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class InteractTreeAction : WorldInteractActionBase
{
	private int m_Level;

	private WorldInteractObject m_RootInteract;

	private List<WorldInteractObject> m_InteractList = new List<WorldInteractObject>();

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_RootInteract = null;
		m_InteractList.Clear();
		m_Level = 0;
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnDestroy()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnInteractBtnClick, OnInteractBtnClick);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryEnd, OnStoryEnd);
		base.OnDestroy();
	}

	private void OnStoryEnd(EWorldEvent id, VarList args)
	{
		if (m_RootInteract != null)
		{
			UpdateInteractsVisible();
		}
	}

	private void OnInteractBtnClick(EWorldEvent id, VarList args)
	{
		if (m_RootInteract == null)
		{
			return;
		}
		int num = args.GetInt(0);
		if (m_RootInteract.GetSID() == num)
		{
			m_Level = 1 - m_Level;
			return;
		}
		foreach (WorldInteractObject interact in m_InteractList)
		{
			if (interact.GetSID() == num)
			{
				m_Level = 1 - m_Level;
				UpdateInteractsVisible(forceHide: true);
				break;
			}
		}
	}

	private void UpdateInteractsVisible(bool forceHide = false)
	{
		if (m_RootInteract == null)
		{
			return;
		}
		AzurWorld.InteractMgr.SetWorldInteractEnabled(m_RootInteract.GetSID(), m_Level == 0 && !forceHide);
		foreach (WorldInteractObject interact in m_InteractList)
		{
			AzurWorld.InteractMgr.SetWorldInteractEnabled(interact.GetSID(), m_Level == 1 && !forceHide);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Leave:
			m_Level = 0;
			UpdateInteractsVisible(forceHide: true);
			break;
		case WorldInteractActionInvoker.InteractReason.Enter:
			m_Level = 0;
			UpdateInteractsVisible();
			break;
		}
	}
}
