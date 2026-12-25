using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class AnimController
{
	private bool m_rootMotionEnabled;

	private float m_dramaAnimSpeed = 1f;

	private float m_dramaAnimSpeedRecoverTime;

	private Timer m_delayPlayTimer = new Timer();

	protected PriorityStack<float> m_animSpeedStack = new PriorityStack<float>();

	private Action m_actionOnAnimChanged;

	public float rootMotionRatioXZ = 1f;

	public float rootMotionRatioY = 1f;

	public virtual bool rootMotionEnabled
	{
		get
		{
			return m_rootMotionEnabled;
		}
		set
		{
			m_rootMotionEnabled = value;
		}
	}

	public virtual Vector3 rootMotionDeltaPos => Vector3.zero;

	public virtual Quaternion rootMotionTargetRotation => Quaternion.identity;

	public virtual float speed => m_animSpeedStack.topValue * m_dramaAnimSpeed;

	public virtual string blendIdleTriggerName => "BlendIdleTrigger";

	public virtual string cutIdleTriggerName => "CutIdleTrigger";

	public virtual string cutIdleImmTriggerName => "CutIdleImmTrigger";

	public virtual string dummyClipName => ConstDefine.m_dummyClipName;

	public virtual string dummyExtraClipName => ConstDefine.m_dummyExtraClipName;

	public virtual string normalIdleClipName => "NormalIdle";

	public virtual string combatIdleClipName => "Combat_Idle";

	public float PlayState(string p1, bool p2 = false, float p3 = 0f, float p4 = 0f)
	{
		m_delayPlayTimer.Reset();
		return OnPlayState(p1, p2, p3, p4);
	}

	protected virtual float OnPlayState(string p1, bool p2 = false, float p3 = 0f, float p4 = 0f)
	{
		return 0f;
	}

	public void DelayPlayState(float p1, string p2, bool p3 = false, float p4 = 0f)
	{
		m_delayPlayTimer.Start(p1, () =>
		{
			PlayState(p2, p3, p4);
		});
	}

	public virtual void Tick(float p1)
	{
		m_delayPlayTimer.Tick(p1);
		if (m_dramaAnimSpeedRecoverTime > float.Epsilon)
		{
			m_dramaAnimSpeedRecoverTime -= p1 * speed;
			if (m_dramaAnimSpeedRecoverTime <= float.Epsilon)
			{
				m_dramaAnimSpeed = 1f;
				RefreshAnimSpeed();
			}
		}
	}

	public void Init()
	{
		OnInit();
	}

	public void UnInit()
	{
		m_rootMotionEnabled = false;
		m_actionOnAnimChanged = null;
		m_delayPlayTimer.Reset();
		m_animSpeedStack.RemoveAll();
		OnUnInit();
	}

	protected virtual void OnInit()
	{
		m_animSpeedStack.Init(0, 1f, OnAnimSpeedStackTopChanged);
	}

	protected virtual void OnUnInit()
	{
		m_animSpeedStack.RemoveAll();
		m_delayPlayTimer.Reset();
	}

	private void OnAnimSpeedStackTopChanged(PriorityStack<float> p1)
	{
		RefreshAnimSpeed();
	}

	public virtual void SetClipOverrideName(string p1, EIdleOverridePriority p2, string p3)
	{
	}

	public virtual bool CanReplaceClip(string p1, string p2)
	{
		return false;
	}

	public virtual void InitAnimationClipList(IList<AnimationClip> p1, bool p2, List<string> p3 = null)
	{
	}

	public virtual void ResetClipOverrideName(string p1, EIdleOverridePriority p2)
	{
	}

	public virtual bool ReplaceOverClipToInit(string p1)
	{
		return false;
	}

	public virtual bool ReplaceOverClip(string p1, string p2)
	{
		return false;
	}

	public virtual float PlayDummyClip(string p1, bool p2 = false, float p3 = 0f, EDummyReturnType p4 = EDummyReturnType.None)
	{
		return 0f;
	}

	public virtual void PlayDummyToFinish()
	{
	}

	public void SetDramaAnimationSpeed(float p1, float p2)
	{
		if (p2 > float.Epsilon)
		{
			m_dramaAnimSpeed = p1;
			m_dramaAnimSpeedRecoverTime = p2;
			RefreshAnimSpeed();
		}
		else
		{
			ResetDramaAnimationSpeed();
		}
	}

	public void ResetDramaAnimationSpeed()
	{
		m_dramaAnimSpeed = 1f;
		m_dramaAnimSpeedRecoverTime = 0f;
		RefreshAnimSpeed();
	}

	protected virtual void RefreshAnimSpeed()
	{
	}

	public virtual bool HasParam(string p1)
	{
		return false;
	}

	public virtual void SetTrigger(string p1)
	{
	}

	public virtual void ResetTrigger(string p1)
	{
	}

	public virtual void SetParam(string p1, bool p2)
	{
	}

	public virtual void SetParam(string p1, float p2)
	{
	}

	public virtual bool GetParam(string p1)
	{
		return false;
	}

	public virtual bool IsCurAnimationLoop()
	{
		return false;
	}

	public void RegisterAnimChanged(Action p1)
	{
		m_actionOnAnimChanged = (Action)Delegate.Combine(m_actionOnAnimChanged, p1);
	}

	public void UnRegisterAnimChanged(Action p1)
	{
		m_actionOnAnimChanged = (Action)Delegate.Remove(m_actionOnAnimChanged, p1);
	}

	public virtual bool IsInTransition(int p1)
	{
		return false;
	}

	public void SetSpeed(EActorAnimSpeedPriority p1, float p2)
	{
		m_animSpeedStack.AddItem((int)p1, p2);
	}

	public void ResetSpeed(EActorAnimSpeedPriority p1)
	{
		m_animSpeedStack.Remove((int)p1);
	}

	public virtual void SaveState()
	{
	}

	public virtual void LoadState()
	{
	}

	public virtual bool IsCurAnimatorStateName(string p1, int p2)
	{
		return false;
	}

	public void ResetRootMotionRatio()
	{
		rootMotionRatioXZ = 1f;
		rootMotionRatioY = 1f;
	}

	protected void NotifyAnimChanged()
	{
		if (m_actionOnAnimChanged != null)
		{
			m_actionOnAnimChanged();
		}
	}
}
