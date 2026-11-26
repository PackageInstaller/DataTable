using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.World.PerformAction;

public class PlayAnimBySetIntAction : BasePerformAction
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ERunning,
		EEnd
	}

	private Action<int, StateNotifyType, string> m_OnStateChangeAction;

	private string m_TriggerName;

	private string m_AnimName;

	private float m_WaitTime;

	private float m_CurrentTime;

	private int m_ActID;

	private EAnimStatus m_AnimStatus;

	private bool m_HideHud;

	private bool m_NeedAutoStop;

	private bool m_IsLoop;

	private bool m_IsIdle;

	private bool m_IsExitIdle;

	private bool m_IsNeedRootMotion;

	private bool m_HaveListenStateChange;

	public override bool UseRootMotion => m_IsNeedRootMotion;

	public override bool NeedHideHud => m_HideHud;

	private Action<int, StateNotifyType, string> OnStateChangeAction => m_OnStateChangeAction ?? (m_OnStateChangeAction = OnStateChange);

	public void SetParam(string triggerName, float waitTime, bool hideHud, bool needAutoStop = false)
	{
		m_TriggerName = triggerName;
		m_WaitTime = waitTime;
		m_HideHud = hideHud;
		m_NeedAutoStop = needAutoStop;
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_AnimStatus = EAnimStatus.ENone;
		if (!InitParam())
		{
			Stop();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_AnimStatus == EAnimStatus.ENone && WorldConst.AnimationStateName.IsIdleAnim(m_WorldEntity.data.animator.GetCurrentAnimatorStateInfo(0).name))
		{
			m_AnimStatus = EAnimStatus.EStart;
		}
		if (m_AnimStatus == EAnimStatus.EStart)
		{
			SetInt(m_ActID);
			AddStateChangeListener();
			m_AnimStatus = EAnimStatus.ERunning;
		}
		if (m_AnimStatus != EAnimStatus.ERunning || !m_IsLoop || !m_IsExitIdle)
		{
			return;
		}
		if (m_NeedAutoStop && m_CurrentTime > m_WaitTime)
		{
			SetInt(0);
			if (m_IsIdle)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				End();
			}
		}
		m_CurrentTime += deltaTime;
	}

	protected override void OnEnd(bool success = true)
	{
		base.OnEnd(success);
		SetInt(0);
		RemoveStateChangeListener();
	}

	public void RequestGracefulStop()
	{
		if (m_AnimStatus == EAnimStatus.ERunning)
		{
			SetInt(0);
		}
		else
		{
			End(success: false);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AnimStatus = EAnimStatus.ENone;
		m_IsLoop = false;
		m_IsIdle = false;
		m_IsExitIdle = false;
		m_IsNeedRootMotion = false;
		m_CurrentTime = 0f;
		m_NeedAutoStop = true;
		m_HideHud = false;
		m_WaitTime = 0f;
		m_TriggerName = null;
	}

	private bool InitParam()
	{
		string triggerName = m_TriggerName;
		if (string.IsNullOrEmpty(triggerName))
		{
			return false;
		}
		if (!TDWorldMonsterActionMapTable.TryGetActionActId(m_WorldEntity.data.unitConfig.id, triggerName, out var actId))
		{
			return false;
		}
		if (actId > 100)
		{
			m_IsLoop = true;
		}
		if (actId == 0)
		{
			m_IsLoop = true;
			m_IsIdle = true;
			m_IsExitIdle = true;
		}
		m_ActID = actId;
		m_IsNeedRootMotion = TDWorldMonsterActionMapTable.GetActionOpenRootMotion(m_WorldEntity.data.unitConfig.id, triggerName);
		return true;
	}

	private void SetInt(int value)
	{
		if (m_WorldEntity.IsValid() && (bool)m_WorldEntity.data.animator)
		{
			m_WorldEntity.data.animator.SetInteger(AnimParamHash.WorldAct, value);
		}
	}

	protected void AddStateChangeListener()
	{
		if (!m_HaveListenStateChange)
		{
			m_HaveListenStateChange = true;
			if (m_WorldEntity.IsValid())
			{
				m_WorldEntity.handler.animatorStateChangeHandler.Add(OnStateChangeAction);
			}
		}
	}

	protected void RemoveStateChangeListener()
	{
		if (m_HaveListenStateChange)
		{
			m_HaveListenStateChange = false;
			if (m_WorldEntity.IsValid())
			{
				m_WorldEntity.handler.animatorStateChangeHandler.Remove(OnStateChangeAction);
			}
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
			if (m_AnimStatus == EAnimStatus.ERunning && !m_IsLoop && name.Contains("_Loop"))
			{
				m_IsLoop = true;
			}
			if (m_AnimStatus == EAnimStatus.ERunning && !WorldConst.AnimationStateName.IsIdleAnim(name))
			{
				m_AnimName = name;
			}
			break;
		case StateNotifyType.Exit:
			if (m_AnimStatus == EAnimStatus.ERunning && name == m_AnimName)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				End();
			}
			if (m_AnimStatus == EAnimStatus.ERunning && WorldConst.AnimationStateName.IsIdleAnim(name))
			{
				m_IsExitIdle = true;
			}
			break;
		}
	}
}
