using Entitas;
using UnityEngine;

namespace CSnap.Client;

public abstract class MaterialLerpCtrl : IResetable
{
	public Material[] TargetMaterials;

	protected float m_CurrentTime;

	protected float m_DelayTime;

	protected float m_DurationTime;

	public bool Done { get; protected set; }

	protected void Init(float delayTime, float durationTime)
	{
		m_DelayTime = delayTime;
		m_DurationTime = durationTime;
	}

	public abstract void UpdateTime(float elapseTime);

	public virtual void Reset()
	{
		TargetMaterials = null;
		m_CurrentTime = 0f;
		m_DelayTime = 0f;
		m_DurationTime = 0f;
	}
}
