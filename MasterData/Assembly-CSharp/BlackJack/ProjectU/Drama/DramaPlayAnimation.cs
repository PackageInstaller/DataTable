using System;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayAnimation : DramaBase
{
	public string path;

	public string replaceName;

	private float m_speed = 1f;

	private bool m_notifyAnimEnd;

	public float xzRatioRootMotion = 1f;

	public float yRatioRootMotion = 1f;

	public Action actionOnStart;

	public float validTime = -1f;

	public SceneActorBase actor;

	public bool blendIdleTrigger;

	private float m_duration;

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "notifyAnimEnd")
		{
			_1 = m_notifyAnimEnd;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "speed")
		{
			_1 = m_speed;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "notifyAnimEnd")
		{
			m_notifyAnimEnd = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "speed")
		{
			m_speed = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		bool result = TryGet("path", ref path);
		TryGet("replaceName", ref replaceName);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (actor == null || actor.AnimCtrl == null)
		{
			mbCheckEnd = true;
			return;
		}
		actor.ResetAnimatorTrigger(actor.AnimCtrl.cutIdleTriggerName);
		actor.ResetAnimatorTrigger(actor.AnimCtrl.blendIdleTriggerName);
		actor.ResetAnimatorTrigger(actor.AnimCtrl.cutIdleImmTriggerName);
		if (!string.IsNullOrEmpty(replaceName))
		{
			m_duration = actor.PlayDummyAnimation(replaceName, _1: true, 0f, blendIdleTrigger ? EDummyReturnType.Blend : EDummyReturnType.None);
			actor.SetDramaAnimationSpeed((m_speed <= float.Epsilon) ? 1f : m_speed, m_duration);
			OnPlaySuccess();
		}
		else
		{
			PlayInternal();
		}
	}

	private void PlayInternal()
	{
		if (blendIdleTrigger)
		{
			actor.SetAnimatorTrigger(actor.AnimCtrl.blendIdleTriggerName);
		}
		m_duration = actor.PlayAnimation(path, true);
		actor.SetDramaAnimationSpeed((m_speed <= float.Epsilon) ? 1f : m_speed, m_duration);
		OnPlaySuccess();
	}

	private void OnPlaySuccess()
	{
		if (validTime >= 0f)
		{
			m_duration = validTime;
		}
		actor.SetHorizontalMotionRootRatio(xzRatioRootMotion);
		actor.SetVerticalMotionRootRatio(yRatioRootMotion);
		if (m_notifyAnimEnd)
		{
			actor.RegisterAnimChanged(OnAnimEnd);
		}
		if (actionOnStart != null)
		{
			actionOnStart();
		}
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		if (m_notifyAnimEnd)
		{
			actor.UnRegisterAnimChanged(OnAnimEnd);
		}
	}

	private void OnAnimEnd()
	{
		Seq.Timeline.NotifyAnimEnd();
	}

	protected override void OnTick(float _1)
	{
		m_duration -= _1;
		if (m_duration <= 0f)
		{
			mbCheckEnd = true;
		}
	}
}
