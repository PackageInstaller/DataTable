using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class DimmingComponent : CameraComponent
{
	private float time;

	private float currentTime;

	private AnimationCurve rCurve;

	private AnimationCurve gCurve;

	private AnimationCurve bCurve;

	private bool free = true;

	private Uber m_uber;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		(option as Volume).sharedProfile.TryGet<Uber>(out m_uber);
		m_uber.active = false;
	}

	public void UpdateDimming()
	{
		if (!free)
		{
			if (currentTime > time)
			{
				Stop();
				return;
			}
			currentTime += Time.deltaTime;
			float num = currentTime / time;
			float r = rCurve.Evaluate(num);
			float g = gCurve.Evaluate(num);
			float b = bCurve.Evaluate(num);
			Color value = m_uber.colorFilter.value;
			value.r = r;
			value.g = g;
			value.b = b;
			m_uber.colorFilter.value = value;
		}
	}

	public void StartDimming(AnimationCurve rCurve, AnimationCurve gCurve, AnimationCurve bCurve, float time)
	{
		this.rCurve = rCurve;
		this.gCurve = gCurve;
		this.bCurve = bCurve;
		this.time = time;
		currentTime = 0f;
		free = false;
		m_uber.active = true;
	}

	public void Stop()
	{
		free = true;
		if ((bool)m_uber)
		{
			m_uber.active = false;
		}
	}

	public override void Dispose()
	{
		if ((bool)m_uber)
		{
			m_uber.active = false;
		}
		free = true;
		rCurve = null;
		gCurve = null;
		bCurve = null;
	}
}
