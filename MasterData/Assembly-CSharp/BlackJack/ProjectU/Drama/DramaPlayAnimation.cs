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

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "notifyAnimEnd")
		{
			p2 = m_notifyAnimEnd;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "speed")
		{
			p2 = m_speed;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "notifyAnimEnd")
		{
			m_notifyAnimEnd = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "speed")
		{
			m_speed = p2;
		}
		base.Set(p1, p2);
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
			m_duration = actor.PlayDummyAnimation(replaceName, p2: true, 0f, blendIdleTrigger ? EDummyReturnType.Blend : EDummyReturnType.None);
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
		m_duration = actor.PlayAnimation(path, p2: true);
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

	protected override void OnTick(float p1)
	{
		m_duration -= p1;
		if (m_duration <= 0f)
		{
			mbCheckEnd = true;
		}
	}
}
