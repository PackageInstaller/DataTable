using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldKiboAnimHandlerManager
{
	private SceneComponent m_SceneComp;

	private WorldUnitAnimComponent m_AnimComp;

	private int m_SelfIncreaseHandlerId;

	private int m_CurrentHandlerId;

	private int m_CurrentPerformId;

	private int m_CurrentActId;

	private string m_CurrentTriggerName;

	private float m_CurrentWaitTime;

	private float m_CurrentElapsedTime;

	private bool m_CurrentHideHud;

	private bool m_CurrentNeedAutoStop;

	private bool m_IsPlaying;

	private Action<bool> m_OnComplete;

	private Action<int, bool> m_ThisOnPerformEnd;

	public void Init(SceneComponent sceneComp, WorldUnitAnimComponent animComp)
	{
		m_SceneComp = sceneComp;
		m_AnimComp = animComp;
		m_SelfIncreaseHandlerId = 0;
		m_CurrentHandlerId = 0;
		m_CurrentPerformId = 0;
		m_ThisOnPerformEnd = OnPerformEnd;
	}

	public void Clear()
	{
		StopCurrentAction(success: false, invokeCallback: false);
		m_SceneComp = null;
		m_AnimComp = null;
		m_ThisOnPerformEnd = null;
		m_SelfIncreaseHandlerId = 0;
	}

	public int PlayKiboAction(string triggerName, float waitTime, bool hideHud = false, bool needAutoStop = true, Action<bool> onComplete = null)
	{
		if (string.IsNullOrEmpty(triggerName))
		{
			onComplete?.Invoke(obj: false);
			return 0;
		}
		int actId = ResolveActId(triggerName);
		return PlayKiboActionInternal(triggerName, actId, waitTime, hideHud, needAutoStop, onComplete);
	}

	public bool StopKiboAction(int handlerId)
	{
		if (!m_IsPlaying || handlerId == 0 || handlerId != m_CurrentHandlerId)
		{
			return true;
		}
		StopCurrentAction(success: false, invokeCallback: true);
		return false;
	}

	public void Update(float dt)
	{
		if (m_IsPlaying)
		{
			m_CurrentElapsedTime += dt;
			if (m_CurrentNeedAutoStop && !(m_CurrentWaitTime <= 0f) && !(m_CurrentElapsedTime < m_CurrentWaitTime))
			{
				StopCurrentAction(success: true, invokeCallback: true);
			}
		}
	}

	public void OnSwitchViewType(bool isEntity2VATInstance)
	{
		if (!m_IsPlaying)
		{
			return;
		}
		WorldEntity instance2;
		if (isEntity2VATInstance)
		{
			if (TryGetEntity(out var entity) && m_CurrentPerformId != 0)
			{
				PresentationUtility.SyncStopPerformAction(entity, m_CurrentPerformId);
				m_CurrentPerformId = 0;
			}
			if (m_SceneComp.TryGetCertainInstance<VATInstance>(ESceneViewType.WorldInstance, out var instance))
			{
				ApplyActionOnVATInstance(instance, m_CurrentActId);
			}
		}
		else if (m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out instance2))
		{
			ApplyActionOnEntity(instance2, GetRemainingWaitTime());
		}
	}

	private int PlayKiboActionInternal(string triggerName, int actId, float waitTime, bool hideHud, bool needAutoStop, Action<bool> onComplete)
	{
		StopCurrentAction(success: false, invokeCallback: true);
		m_CurrentHandlerId = GetNewHandlerId();
		m_CurrentPerformId = 0;
		m_CurrentTriggerName = triggerName;
		m_CurrentActId = actId;
		m_CurrentWaitTime = Mathf.Max(0f, waitTime);
		m_CurrentElapsedTime = 0f;
		m_CurrentHideHud = hideHud;
		m_CurrentNeedAutoStop = needAutoStop;
		m_OnComplete = onComplete;
		m_IsPlaying = true;
		if (!ApplyActionOnCurrentView())
		{
			StopCurrentAction(success: false, invokeCallback: true);
			return 0;
		}
		return m_CurrentHandlerId;
	}

	private bool ApplyActionOnCurrentView()
	{
		if (m_SceneComp == null)
		{
			return false;
		}
		switch (m_SceneComp.SceneViewType)
		{
		case ESceneViewType.WorldEntity:
		{
			if (!m_SceneComp.GetInstance<WorldEntity>(out var instance2))
			{
				return false;
			}
			return ApplyActionOnEntity(instance2, m_CurrentWaitTime);
		}
		case ESceneViewType.WorldInstance:
		{
			if (!m_SceneComp.GetInstance<VATInstance>(out var instance))
			{
				return false;
			}
			return ApplyActionOnVATInstance(instance, m_CurrentActId);
		}
		default:
			return false;
		}
	}

	private bool ApplyActionOnEntity(WorldEntity entity, float waitTime)
	{
		if (entity == null || entity.worldData.PerformProperty == null || entity.state.Paused)
		{
			return false;
		}
		m_CurrentPerformId = PresentationUtility.SyncSetPerformAction(entity.BindHandle, PresentationUtility.EPerformActionType.PlayAnimBySetInt, m_CurrentTriggerName, 0f, waitTime, m_CurrentHideHud, m_CurrentNeedAutoStop, m_ThisOnPerformEnd);
		if (m_CurrentPerformId == 0)
		{
			return false;
		}
		entity.state.SetTrigger(entity.state.globalData.Perform);
		return true;
	}

	private bool ApplyActionOnVATInstance(VATInstance instance, int actId)
	{
		if (!instance || !instance.UsesVATAnimator || instance.VATAnimator == null)
		{
			return false;
		}
		instance.VATAnimator.SetInteger("WorldAct", actId);
		return true;
	}

	private void OnPerformEnd(int entityId, bool success)
	{
		if (m_IsPlaying && (!TryGetEntity(out var entity) || entity == null || entity.data == null || entity.data.entityId == entityId))
		{
			StopCurrentAction(success, invokeCallback: true);
		}
	}

	private void StopCurrentAction(bool success, bool invokeCallback)
	{
		if (m_IsPlaying)
		{
			switch (m_SceneComp?.SceneViewType)
			{
			case ESceneViewType.WorldEntity:
			{
				if (m_CurrentPerformId != 0 && TryGetEntity(out var entity))
				{
					PresentationUtility.SyncStopPerformAction(entity, m_CurrentPerformId);
				}
				break;
			}
			case ESceneViewType.WorldInstance:
			{
				if (m_SceneComp.GetInstance<VATInstance>(out var instance) && instance.UsesVATAnimator)
				{
					instance.VATAnimator.SetInteger("WorldAct", 0);
				}
				break;
			}
			}
		}
		Action<bool> obj = (invokeCallback ? m_OnComplete : null);
		ResetCurrentAction();
		obj?.Invoke(success);
	}

	private void ResetCurrentAction()
	{
		m_IsPlaying = false;
		m_CurrentHandlerId = 0;
		m_CurrentPerformId = 0;
		m_CurrentActId = 0;
		m_CurrentTriggerName = null;
		m_CurrentWaitTime = 0f;
		m_CurrentElapsedTime = 0f;
		m_CurrentHideHud = false;
		m_CurrentNeedAutoStop = true;
		m_OnComplete = null;
	}

	private float GetRemainingWaitTime()
	{
		if (!m_CurrentNeedAutoStop)
		{
			return m_CurrentWaitTime;
		}
		return Mathf.Max(0f, m_CurrentWaitTime - m_CurrentElapsedTime);
	}

	private int ResolveActId(string triggerName)
	{
		if (string.IsNullOrEmpty(triggerName) || m_AnimComp == null)
		{
			return 0;
		}
		return m_AnimComp.GetKiboActionActId(triggerName);
	}

	private int GetNewHandlerId()
	{
		return ++m_SelfIncreaseHandlerId;
	}

	private bool TryGetEntity(out WorldEntity entity)
	{
		entity = null;
		if (m_SceneComp == null)
		{
			return false;
		}
		if (m_SceneComp.SceneViewType == ESceneViewType.WorldEntity)
		{
			return m_SceneComp.GetInstance<WorldEntity>(out entity);
		}
		return m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out entity);
	}
}
