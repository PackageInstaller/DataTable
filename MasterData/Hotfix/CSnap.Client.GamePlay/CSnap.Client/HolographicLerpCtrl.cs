using System;
using UnityEngine;

namespace CSnap.Client;

public class HolographicLerpCtrl : LerpEffectCtrl
{
	public AnimationCurve _curve;

	public void Init(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<LerpEffectCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease = true, AnimationCurve curve = null)
	{
		base.Init(materials, delayTime, durationTime, beginFunc, (Action<LerpEffectCtrl, float>)((LerpEffectCtrl ctrl, float f) =>
		{
			updateFunc?.Invoke(ctrl, f);
		}), doneFunc, autoRelease);
		_curve = curve;
	}

	public override void UpdateTime(float elapseTime)
	{
		if (Done)
		{
			return;
		}
		m_CurrentTime += elapseTime;
		if (!HasBegan && m_CurrentTime - m_DelayTime > 0f && m_BeginFunc != null)
		{
			m_BeginFunc(this);
			HasBegan = true;
		}
		if (m_CurrentTime - m_DelayTime - m_DurationTime > 0f)
		{
			if (NeedAutoRelease && DoneFunc != null)
			{
				DoneFunc(this);
			}
			Done = true;
		}
		else if (m_UpdateFunc != null && _curve != null)
		{
			float arg = _curve.Evaluate(m_CurrentTime);
			m_UpdateFunc(this, arg);
		}
	}

	public override void Reset()
	{
		base.Reset();
		_curve = null;
	}
}
