using System;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public abstract class EffectEntity : Entity
{
	protected float _duration;

	protected bool _isLoop;

	public float duration => _duration;

	public bool isLoop => _isLoop;

	public override void OnLoadComplete()
	{
		base.OnLoadComplete();
		InitEffectProp(gameObject);
	}

	protected virtual void InitEffectProp(GameObject gameObject)
	{
		if (TryProcessParticle(gameObject, out var num, out var hasLoop))
		{
			_duration = num;
			_isLoop = hasLoop;
		}
		else
		{
			_duration = 255f;
			_isLoop = true;
		}
	}

	private bool TryProcessParticle(GameObject gameObject, out float duration, out bool hasLoop)
	{
		duration = 0f;
		hasLoop = false;
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		if (componentsInChildren.Length == 0)
		{
			return false;
		}
		ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
		if (component == null && gameObject.transform.childCount == 1)
		{
			component = gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
		}
		float num = GetDuration(component);
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			if ((particleSystem.emission.enabled && particleSystem.emission.burstCount != 0) || (particleSystem.subEmitters.enabled && particleSystem.subEmitters.subEmittersCount != 0) || particleSystem.shape.enabled)
			{
				float num2 = GetDuration(particleSystem);
				if (num2 > 0f)
				{
					duration = Math.Max(duration, num2);
				}
				hasLoop = hasLoop || particleSystem.main.loop;
			}
		}
		if (num > 0f)
		{
			duration = Math.Min(duration, num);
		}
		return true;
	}

	private float GetDuration(ParticleSystem ps)
	{
		if (ps == null)
		{
			return 0f;
		}
		if (ps.main.loop)
		{
			return -1f;
		}
		return ps.main.startDelay.constantMax + ps.main.duration + ps.main.startLifetime.constantMax;
	}

	public override void OnGetFromPool()
	{
		base.OnGetFromPool();
	}

	public override void OnPutBackToPool()
	{
		base.OnPutBackToPool();
	}

	public override void OnReset()
	{
		base.OnReset();
		_duration = 0f;
		_isLoop = false;
	}
}
