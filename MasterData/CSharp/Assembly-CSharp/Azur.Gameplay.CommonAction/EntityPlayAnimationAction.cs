using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.CommonAction;

public class EntityPlayAnimationAction : BaseCommonAction
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ERunning,
		EEnd
	}

	private int m_EntityId;

	private string m_AnimName;

	private float m_WaitTime;

	private string m_PlayAnimName;

	private float m_CurWaitTime;

	private bool m_CachedSuccess;

	private bool m_IsAnimCompleted;

	private EAnimStatus m_AnimStatus;

	private bool m_IsLoop;

	private WorldEntity m_Entity;

	private bool m_IsAddState;

	private int m_HandlerID;

	private Action<bool> m_OnAnimationEndCall;

	private Action<int> m_OnAnimationHandlerCreateCall;

	protected override void OnCreate()
	{
		base.OnCreate();
		if (m_OnAnimationEndCall == null)
		{
			m_OnAnimationEndCall = OnAnimationEndCall;
		}
		if (m_OnAnimationHandlerCreateCall == null)
		{
			m_OnAnimationHandlerCreateCall = OnAnimationHandlerCreateCall;
		}
	}

	protected override void OnExecute()
	{
		EntityPlayAnimationActionData entityPlayAnimationActionData = GetConfigData<EntityPlayAnimationActionData>();
		if (entityPlayAnimationActionData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!m_CommonBlackBoard.GetValue<int>("entityId", out m_EntityId))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_EntityId);
		if (aliveEntity == null || aliveEntity.entity == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_Entity = aliveEntity.entity as WorldEntity;
		if (m_Entity == null || m_Entity.data == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		m_AnimName = entityPlayAnimationActionData.animName;
		m_WaitTime = entityPlayAnimationActionData.defaultWaitTime;
		m_IsAnimCompleted = false;
		m_Entity.PlayWorldAnimation(m_AnimName, m_WaitTime, m_OnAnimationEndCall, m_OnAnimationHandlerCreateCall, entityPlayAnimationActionData.weaponeId);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_WaitTime > 0f)
		{
			m_WaitTime -= deltaTime;
		}
		CheckIsReallyEnd();
	}

	protected override void OnDispose()
	{
	}

	protected override void OnStop()
	{
		if (m_HandlerID > 0)
		{
			m_Entity?.StopWorldAnimation(m_HandlerID);
			m_HandlerID = 0;
		}
		m_EntityId = 0;
		m_AnimName = string.Empty;
		m_WaitTime = 0f;
		m_CachedSuccess = false;
		m_IsAnimCompleted = false;
		m_CurWaitTime = 0f;
		m_IsLoop = false;
		m_IsAddState = false;
		m_PlayAnimName = string.Empty;
		m_AnimStatus = EAnimStatus.ENone;
		RemoveAnimStateListener();
		SetStatus(ECommonActionStatus.End);
		m_Entity = null;
	}

	private void OnAnimationEndCall(bool success)
	{
		m_HandlerID = 0;
		m_CachedSuccess = success;
		m_IsAnimCompleted = true;
		CheckIsReallyEnd();
	}

	private void CheckIsReallyEnd()
	{
		if (!(m_WaitTime > 0f) && m_IsAnimCompleted)
		{
			SetStatus(m_CachedSuccess ? ECommonActionStatus.Success : ECommonActionStatus.Fail);
		}
	}

	private void OnAnimationHandlerCreateCall(int handlerID)
	{
		m_HandlerID = handlerID;
	}

	private void RemoveAnimStateListener()
	{
		if (m_IsAddState)
		{
			m_Entity.handler.animatorStateChangeHandler.Remove(OnStateChange);
		}
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer != 0)
		{
			return;
		}
		switch (type)
		{
		case StateNotifyType.PrepEnter:
			if (m_AnimStatus == EAnimStatus.ERunning && !m_IsLoop && name.Contains("_loop"))
			{
				m_IsLoop = true;
			}
			if (m_AnimStatus == EAnimStatus.ERunning && name != "Idle")
			{
				m_PlayAnimName = name;
			}
			break;
		case StateNotifyType.Exit:
			if (m_AnimStatus == EAnimStatus.ERunning && name == m_PlayAnimName)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				SetStatus(ECommonActionStatus.Success);
			}
			break;
		}
	}
}
