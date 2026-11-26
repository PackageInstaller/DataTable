using System;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class CheckInteractInOutComponent : PlayableObjectComponent
{
	private const int IN_RANGE_INTERACT_ID = 4140;

	private const int OUT_RANGE_INTERACT_ID = 4141;

	private int m_InInteractSId;

	private int m_OutInteractSId;

	private float m_Range;

	private Action m_OnEnter;

	private Action m_OnExit;

	private bool m_HasEnteredRange;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ClearEntityInteract();
		m_OnEnter = null;
		m_OnExit = null;
	}

	public void Initialize(float range, Action onEnterAct, Action onExitAct)
	{
		m_Range = range;
		m_OnEnter = onEnterAct;
		m_OnExit = onExitAct;
		ClearEntityInteract();
		if (!iPlayableObject.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, 4140);
		if (worldInteractObject != null)
		{
			WorldInteractObject worldInteractObject2 = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, 4141);
			if (worldInteractObject2 == null)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(entityHandle, worldInteractObject.GetSID());
				return;
			}
			if (!worldInteractObject.TrySetEnterAction(OnEnter) || !worldInteractObject2.TrySetLeaveAction(OnExit))
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(entityHandle, worldInteractObject.GetSID());
				AzurWorld.InteractMgr.RemoveInteractBySId(entityHandle, worldInteractObject2.GetSID());
				return;
			}
			m_InInteractSId = worldInteractObject.GetSID();
			worldInteractObject.UpdateCheckRange(m_Range);
			m_OutInteractSId = worldInteractObject2.GetSID();
			worldInteractObject2.UpdateCheckRange(m_Range);
		}
	}

	public void ClearEntityInteract()
	{
		m_HasEnteredRange = false;
		iPlayableObject.TryGetWorldEntity(out var entityHandle);
		if (m_InInteractSId != 0)
		{
			AzurWorld.InteractMgr.RemoveInteractBySId(entityHandle, m_InInteractSId);
		}
		m_InInteractSId = 0;
		if (m_OutInteractSId != 0)
		{
			AzurWorld.InteractMgr.RemoveInteractBySId(entityHandle, m_OutInteractSId);
		}
		m_OutInteractSId = 0;
	}

	public void ClearEntityInteractByConfig(GameObject gameObject)
	{
		AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(gameObject, 4140);
		AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(gameObject, 4141);
	}

	private void OnEnter()
	{
		m_HasEnteredRange = true;
		m_OnEnter?.Invoke();
	}

	private void OnExit()
	{
		if (m_HasEnteredRange)
		{
			m_HasEnteredRange = false;
			m_OnExit?.Invoke();
		}
	}
}
