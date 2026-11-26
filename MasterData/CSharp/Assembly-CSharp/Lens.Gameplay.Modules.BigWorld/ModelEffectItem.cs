using System;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModelEffectItem : IUpdate, IClass
{
	public bool isFinish;

	public int sID;

	protected GameObject m_go;

	protected float m_duration;

	protected Action<int> m_endCb;

	protected ModelEffectInfo m_info;

	public bool staticLateUpdateCondition { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		sID = -1;
		m_go = null;
		m_duration = -1f;
		m_endCb = null;
		isFinish = false;
		m_info = null;
	}

	public virtual void Stop(bool runCb)
	{
	}

	public virtual void Init(int sId, GameObject go, float duration, ModelEffectInfo info, Action<int> endCb)
	{
		sID = sId;
		m_go = go;
		m_duration = duration;
		m_endCb = endCb;
		m_info = info;
		isFinish = false;
	}

	public virtual bool TryGetProgressValue(out float value)
	{
		value = 0f;
		return false;
	}

	public virtual void SetStartValue(float startValue)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	public virtual void OnUpdateImp()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		OnUpdateImp();
	}

	public virtual void OnLateUpdate()
	{
	}
}
