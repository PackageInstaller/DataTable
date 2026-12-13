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

	public float PlayState(string _1, bool _1 = false, float _1 = 0f, float _1 = 0f)
	{
		m_delayPlayTimer.Reset();
		return OnPlayState(_1, _1, _1, _1);
	}

	protected virtual float OnPlayState(string _1, bool _1 = false, float _1 = 0f, float _1 = 0f)
	{
		return 0f;
	}

	public void DelayPlayState(float _1, string _1, bool _1 = false, float _1 = 0f)
	{
		m_delayPlayTimer.Start(_1, () =>
		{
			PlayState(_1, _1, _1);
		});
	}

	public virtual void Tick(float _1)
	{
		m_delayPlayTimer.Tick(_1);
		if (m_dramaAnimSpeedRecoverTime > float.Epsilon)
		{
			m_dramaAnimSpeedRecoverTime -= _1 * speed;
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

	private void OnAnimSpeedStackTopChanged(PriorityStack<float> _1)
	{
		RefreshAnimSpeed();
	}

	public virtual void SetClipOverrideName(string _1, EIdleOverridePriority _1, string _1)
	{
	}

	public virtual bool CanReplaceClip(string _1, string _1)
	{
		return false;
	}

	public virtual void InitAnimationClipList(IList<AnimationClip> _1, bool _1, List<string> _1 = null)
	{
	}

	public virtual void ResetClipOverrideName(string _1, EIdleOverridePriority _1)
	{
	}

	public virtual bool ReplaceOverClipToInit(string _1)
	{
		return false;
	}

	public virtual bool ReplaceOverClip(string _1, string _1)
	{
		return false;
	}

	public virtual float PlayDummyClip(string _1, bool _1 = false, float _1 = 0f, EDummyReturnType _1 = EDummyReturnType.None)
	{
		return 0f;
	}

	public virtual void PlayDummyToFinish()
	{
	}

	public void SetDramaAnimationSpeed(float _1, float _1)
	{
		if (_1 > float.Epsilon)
		{
			m_dramaAnimSpeed = _1;
			m_dramaAnimSpeedRecoverTime = _1;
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

	public virtual bool HasParam(string _1)
	{
		return false;
	}

	public virtual void SetTrigger(string _1)
	{
	}

	public virtual void ResetTrigger(string _1)
	{
	}

	public virtual void SetParam(string _1, bool _1)
	{
	}

	public virtual void SetParam(string _1, float _1)
	{
	}

	public virtual bool GetParam(string _1)
	{
		return false;
	}

	public virtual bool IsCurAnimationLoop()
	{
		return false;
	}

	public void RegisterAnimChanged(Action _1)
	{
		m_actionOnAnimChanged = (Action)Delegate.Combine(m_actionOnAnimChanged, _1);
	}

	public void UnRegisterAnimChanged(Action _1)
	{
		m_actionOnAnimChanged = (Action)Delegate.Remove(m_actionOnAnimChanged, _1);
	}

	public virtual bool IsInTransition(int _1)
	{
		return false;
	}

	public void SetSpeed(EActorAnimSpeedPriority _1, float _1)
	{
		m_animSpeedStack.AddItem((int)_1, _1);
	}

	public void ResetSpeed(EActorAnimSpeedPriority _1)
	{
		m_animSpeedStack.Remove((int)_1);
	}

	public virtual void SaveState()
	{
	}

	public virtual void LoadState()
	{
	}

	public virtual bool IsCurAnimatorStateName(string _1, int _1)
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
