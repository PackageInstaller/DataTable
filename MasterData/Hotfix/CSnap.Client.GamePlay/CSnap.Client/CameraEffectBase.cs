using System;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class CameraEffectBase : IComparable<CameraEffectBase>, IResetable
{
	public string EffectName;

	private CameraEffectConfigBase _config;

	public float LifeTime;

	public float EffectAttenuationCurveX;

	public bool StartExit;

	public bool IsAimingEffect;

	public CameraEffectLayer EffectLayer => _config.effectLayer;

	public float Duration => _config.effectDuration;

	public virtual void Init(CameraEffectConfigBase config, float effectAttenuationCurveX, bool isAiming)
	{
		_config = config;
		EffectName = _config.name;
		EffectAttenuationCurveX = effectAttenuationCurveX;
		IsAimingEffect = isAiming;
	}

	public abstract void ApplyFrameState(float dt, Quaternion playerRotation, ref CameraEffectState state, Transform root = null);

	public int CompareTo(CameraEffectBase other)
	{
		if (this == other)
		{
			return 0;
		}
		if (other == null)
		{
			return 1;
		}
		int num = -1 * _config.effectPriority.CompareTo(other._config.effectPriority);
		if (num != 0)
		{
			return num;
		}
		return LifeTime.CompareTo(other.LifeTime);
	}

	public virtual void Reset()
	{
		StartExit = false;
		LifeTime = 0f;
		EffectAttenuationCurveX = 0f;
		EffectName = "";
		_config = null;
	}
}
