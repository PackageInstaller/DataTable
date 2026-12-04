using System;
using UnityEngine;

namespace CSnap.Client;

public class LerpEffectCtrl : MaterialLerpCtrl
{
	protected Action<LerpEffectCtrl> m_BeginFunc;

	public Action<LerpEffectCtrl> DoneFunc;

	protected Action<LerpEffectCtrl, float> m_UpdateFunc;

	public bool NeedAutoRelease;

	protected bool HasBegan;

	public float NormalizedLife
	{
		get
		{
			if (Done)
			{
				return 1f;
			}
			if (m_CurrentTime > m_DelayTime)
			{
				return (m_CurrentTime - m_DelayTime) * 1f / m_DurationTime;
			}
			return 0f;
		}
	}

	public override void Reset()
	{
		if (!NeedAutoRelease || !Done)
		{
			if (DoneFunc != null)
			{
				DoneFunc(this);
			}
			Done = true;
		}
		NeedAutoRelease = true;
		HasBegan = false;
		m_BeginFunc = null;
		DoneFunc = null;
		m_UpdateFunc = null;
		base.Reset();
	}

	public void Init(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<LerpEffectCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease = true)
	{
		Init(delayTime, durationTime);
		m_BeginFunc = beginFunc;
		DoneFunc = doneFunc;
		m_UpdateFunc = updateFunc;
		TargetMaterials = materials;
		m_CurrentTime = 0f;
		Done = false;
		NeedAutoRelease = autoRelease;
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
		else if (m_UpdateFunc != null)
		{
			float normalizedLife = NormalizedLife;
			m_UpdateFunc(this, normalizedLife);
		}
	}
}
