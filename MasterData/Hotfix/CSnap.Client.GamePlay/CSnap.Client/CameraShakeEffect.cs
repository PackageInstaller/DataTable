using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class CameraShakeEffect : CameraEffectBase
{
	public bool NeedExitTime;

	public float ExitTime;

	private CameraShakeConfig _shakeConfig;

	private float _lastLifeTime;

	private float _lastSinFuncSamplePosOnX;

	private float _lastSinFuncSamplePosOnY;

	private float _lastSinFuncSamplePosOnZ;

	private float _lastPerlinSamplePosOnX;

	private float _lastPerlinSamplePosOnY;

	private float _lastPerlinSamplePosOnZ;

	private float _lastRotSinFuncSamplePosOnX;

	private float _lastRotSinFuncSamplePosOnY;

	private float _lastRotSinFuncSamplePosOnZ;

	private float _lastRotPerlinSamplePosOnX;

	private float _lastRotPerlinSamplePosOnY;

	private float _lastRotPerlinSamplePosOnZ;

	private Vector3 _lastPositionDelta;

	private Quaternion _lastRotationDelta;

	private float _lastFovDelta;

	private float GetPerlinCurveValue(AnimationCurve shakeCurve, AnimationCurve speedCurve, float speedMagnification, float magnification, float shakeScale, ref float lastPerlinSamplePos)
	{
		float num = shakeCurve.Evaluate(LifeTime) * magnification;
		float num2 = speedCurve.Evaluate(LifeTime) * speedMagnification;
		float num3 = (LifeTime - _lastLifeTime) * num2;
		float num4 = lastPerlinSamplePos + num3;
		float result = Mathf.PerlinNoise(num4, num4) * num * shakeScale;
		lastPerlinSamplePos += num3;
		return result;
	}

	private float GetSinFuncCurveValue(AnimationCurve shakeCurve, AnimationCurve speedCurve, float phase, float speedMagnification, float magnification, float shakeScale, ref float lastSinFuncSamplePos)
	{
		float num = shakeCurve.Evaluate(LifeTime) * magnification;
		float num2 = speedCurve.Evaluate(LifeTime) * speedMagnification;
		float num3 = (LifeTime - _lastLifeTime) * num2;
		float result = Mathf.Sin(lastSinFuncSamplePos + num3 + phase) * num * shakeScale;
		lastSinFuncSamplePos += num3;
		return result;
	}

	private void EffectInit()
	{
		_lastLifeTime = 0f;
		_lastSinFuncSamplePosOnX = 0f;
		_lastSinFuncSamplePosOnY = 0f;
		_lastSinFuncSamplePosOnZ = 0f;
		_lastRotSinFuncSamplePosOnX = 0f;
		_lastRotSinFuncSamplePosOnY = 0f;
		_lastRotSinFuncSamplePosOnZ = 0f;
		int maxExclusive = 10;
		float time = Time.time;
		_lastPerlinSamplePosOnX = time + (float)Random.Range(0, maxExclusive);
		_lastPerlinSamplePosOnY = time + (float)Random.Range(0, maxExclusive);
		_lastPerlinSamplePosOnZ = time + (float)Random.Range(0, maxExclusive);
		_lastRotPerlinSamplePosOnX = time + (float)Random.Range(0, maxExclusive);
		_lastRotPerlinSamplePosOnY = time + (float)Random.Range(0, maxExclusive);
		_lastRotPerlinSamplePosOnZ = time + (float)Random.Range(0, maxExclusive);
		_lastPositionDelta = Vector3.zero;
		_lastRotationDelta = Quaternion.identity;
		_lastFovDelta = 0f;
		ExitTime = 0f;
	}

	public bool TryExit()
	{
		if (NeedExitTime)
		{
			if (ExitTime == 0f)
			{
				ExitTime = _shakeConfig.GetExitLerpCurve().GetInitDuration() + LifeTime;
			}
			return LifeTime >= ExitTime;
		}
		return true;
	}

	private void OnExit(ref CameraEffectState state)
	{
		float t = _shakeConfig.GetExitLerpCurve().Evaluate(ExitTime - LifeTime);
		state.PositionDelta += Vector3.Lerp(_lastPositionDelta, Vector3.zero, t);
		state.RotationDelta *= Quaternion.Lerp(_lastRotationDelta, Quaternion.identity, t);
		state.FovDelta = Mathf.Lerp(_lastFovDelta, 0f, t);
	}

	public override void ApplyFrameState(float dt, Quaternion playerRotation, ref CameraEffectState state, Transform root = null)
	{
		if (Time.timeScale == 0f)
		{
			return;
		}
		if (ExitTime > 0f)
		{
			OnExit(ref state);
			return;
		}
		Transform transform = (_shakeConfig.useCameraDirection ? Camera.main.transform : root);
		if (transform == null)
		{
			return;
		}
		Vector3 vector = transform.forward;
		Vector3 vector2 = transform.right;
		Vector3 vector3 = transform.up;
		if (_shakeConfig.useCameraDirection && playerRotation != Quaternion.identity)
		{
			vector = playerRotation * Vector3.forward;
			vector2 = playerRotation * Vector3.right;
			vector3 = playerRotation * Vector3.up;
		}
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		float num = 0f;
		float num2 = _shakeConfig.ShakeAttenuationCurve.Evaluate(EffectAttenuationCurveX);
		num2 *= (IsAimingEffect ? _shakeConfig.aimingModeShakeRate : 1f);
		if (_shakeConfig.affectPosition)
		{
			CameraShakePositionSettings shakePositionConfig = _shakeConfig.shakePositionConfig;
			if (shakePositionConfig.useFollowShake)
			{
				AnimationCurve followShakeForward = shakePositionConfig.followShakeSetting.followShakeForward;
				AnimationCurve followShakeRight = shakePositionConfig.followShakeSetting.followShakeRight;
				AnimationCurve followShakeUp = shakePositionConfig.followShakeSetting.followShakeUp;
				if (followShakeForward.length > 0)
				{
					zero += vector * (followShakeForward.Evaluate(LifeTime) * num2);
				}
				if (followShakeRight.length > 0)
				{
					zero += vector2 * (followShakeRight.Evaluate(LifeTime) * num2);
				}
				if (followShakeUp.length > 0)
				{
					zero += vector3 * (followShakeUp.Evaluate(LifeTime) * num2);
				}
			}
			if (shakePositionConfig.usePerlinNoiseShake)
			{
				PerlinNoiseSetting perlinNoiseSetting = shakePositionConfig.perlinNoiseSetting;
				if (perlinNoiseSetting.usePerlinNoiseOnX)
				{
					float perlinCurveValue = GetPerlinCurveValue(perlinNoiseSetting.perlinNoiseShakeScaleCurve, perlinNoiseSetting.perlinSampleSpeedCurve, perlinNoiseSetting.perlinNoiseSpeedMagnificationOnX, perlinNoiseSetting.perlinNoiseMagnificationOnX, num2, ref _lastPerlinSamplePosOnX);
					zero += vector2 * perlinCurveValue;
				}
				if (perlinNoiseSetting.usePerlinNoiseOnY)
				{
					float perlinCurveValue2 = GetPerlinCurveValue(perlinNoiseSetting.perlinNoiseShakeScaleCurve, perlinNoiseSetting.perlinSampleSpeedCurve, perlinNoiseSetting.perlinNoiseSpeedMagnificationOnY, perlinNoiseSetting.perlinNoiseMagnificationOnY, num2, ref _lastPerlinSamplePosOnY);
					zero += vector3 * perlinCurveValue2;
				}
				if (perlinNoiseSetting.usePerlinNoiseOnZ)
				{
					float perlinCurveValue3 = GetPerlinCurveValue(perlinNoiseSetting.perlinNoiseShakeScaleCurve, perlinNoiseSetting.perlinSampleSpeedCurve, perlinNoiseSetting.perlinNoiseSpeedMagnificationOnZ, perlinNoiseSetting.perlinNoiseMagnificationOnZ, num2, ref _lastPerlinSamplePosOnZ);
					zero += vector * perlinCurveValue3;
				}
			}
			if (shakePositionConfig.useSinFuncShake)
			{
				SinFuncNoiseSetting sinFuncNoiseSetting = shakePositionConfig.sinFuncNoiseSetting;
				if (sinFuncNoiseSetting.useSinFuncOnX)
				{
					float sinFuncCurveValue = GetSinFuncCurveValue(sinFuncNoiseSetting.sinFuncShakeScaleCurve, sinFuncNoiseSetting.sinFuncSampleSpeedCurve, sinFuncNoiseSetting.samplePhaseOnX, sinFuncNoiseSetting.sinFuncSpeedMagnificationOnX, sinFuncNoiseSetting.sinFuncMagnificationOnX, num2, ref _lastSinFuncSamplePosOnX);
					zero += vector2 * sinFuncCurveValue;
				}
				if (sinFuncNoiseSetting.useSinFuncOnY)
				{
					float sinFuncCurveValue2 = GetSinFuncCurveValue(sinFuncNoiseSetting.sinFuncShakeScaleCurve, sinFuncNoiseSetting.sinFuncSampleSpeedCurve, sinFuncNoiseSetting.samplePhaseOnY, sinFuncNoiseSetting.sinFuncSpeedMagnificationOnY, sinFuncNoiseSetting.sinFuncMagnificationOnY, num2, ref _lastSinFuncSamplePosOnY);
					zero += vector3 * sinFuncCurveValue2;
				}
				if (sinFuncNoiseSetting.useSinFuncOnZ)
				{
					float sinFuncCurveValue3 = GetSinFuncCurveValue(sinFuncNoiseSetting.sinFuncShakeScaleCurve, sinFuncNoiseSetting.sinFuncSampleSpeedCurve, sinFuncNoiseSetting.samplePhaseOnZ, sinFuncNoiseSetting.sinFuncSpeedMagnificationOnZ, sinFuncNoiseSetting.sinFuncMagnificationOnZ, num2, ref _lastSinFuncSamplePosOnZ);
					zero += vector * sinFuncCurveValue3;
				}
			}
			state.PositionDelta += zero;
			_lastPositionDelta = zero;
		}
		if (_shakeConfig.affectLookAt)
		{
			CameraShakeRotationSettings shakeRotationConfig = _shakeConfig.shakeRotationConfig;
			if (shakeRotationConfig.useFollowShake)
			{
				AnimationCurve followShakeRight2 = shakeRotationConfig.followShakeSetting.followShakeRight;
				AnimationCurve followShakeUp2 = shakeRotationConfig.followShakeSetting.followShakeUp;
				AnimationCurve followShakeForward2 = shakeRotationConfig.followShakeSetting.followShakeForward;
				if (followShakeRight2.length > 0)
				{
					zero2.x = followShakeRight2.Evaluate(LifeTime) * num2;
				}
				if (followShakeUp2.length > 0)
				{
					zero2.y = followShakeUp2.Evaluate(LifeTime) * num2;
				}
				if (followShakeForward2.length > 0)
				{
					zero2.z = followShakeForward2.Evaluate(LifeTime) * num2;
				}
			}
			if (shakeRotationConfig.usePerlinNoiseShake)
			{
				PerlinNoiseSetting perlinNoiseSetting2 = shakeRotationConfig.perlinNoiseSetting;
				if (perlinNoiseSetting2.usePerlinNoiseOnX)
				{
					float perlinCurveValue4 = GetPerlinCurveValue(perlinNoiseSetting2.perlinNoiseShakeScaleCurve, perlinNoiseSetting2.perlinSampleSpeedCurve, perlinNoiseSetting2.perlinNoiseSpeedMagnificationOnX, perlinNoiseSetting2.perlinNoiseMagnificationOnX, num2, ref _lastRotPerlinSamplePosOnX);
					zero2.x += perlinCurveValue4;
				}
				if (perlinNoiseSetting2.usePerlinNoiseOnY)
				{
					float perlinCurveValue5 = GetPerlinCurveValue(perlinNoiseSetting2.perlinNoiseShakeScaleCurve, perlinNoiseSetting2.perlinSampleSpeedCurve, perlinNoiseSetting2.perlinNoiseSpeedMagnificationOnY, perlinNoiseSetting2.perlinNoiseMagnificationOnY, num2, ref _lastRotPerlinSamplePosOnY);
					zero2.y += perlinCurveValue5;
				}
				if (perlinNoiseSetting2.usePerlinNoiseOnZ)
				{
					float perlinCurveValue6 = GetPerlinCurveValue(perlinNoiseSetting2.perlinNoiseShakeScaleCurve, perlinNoiseSetting2.perlinSampleSpeedCurve, perlinNoiseSetting2.perlinNoiseSpeedMagnificationOnZ, perlinNoiseSetting2.perlinNoiseMagnificationOnZ, num2, ref _lastRotPerlinSamplePosOnZ);
					zero2.z += perlinCurveValue6;
				}
			}
			if (shakeRotationConfig.useSinFuncShake)
			{
				SinFuncNoiseSetting sinFuncNoiseSetting2 = shakeRotationConfig.sinFuncNoiseSetting;
				if (sinFuncNoiseSetting2.useSinFuncOnX)
				{
					float sinFuncCurveValue4 = GetSinFuncCurveValue(sinFuncNoiseSetting2.sinFuncShakeScaleCurve, sinFuncNoiseSetting2.sinFuncSampleSpeedCurve, sinFuncNoiseSetting2.samplePhaseOnX, sinFuncNoiseSetting2.sinFuncSpeedMagnificationOnX, sinFuncNoiseSetting2.sinFuncMagnificationOnX, num2, ref _lastRotSinFuncSamplePosOnX);
					zero2.x += sinFuncCurveValue4;
				}
				if (sinFuncNoiseSetting2.useSinFuncOnY)
				{
					float sinFuncCurveValue5 = GetSinFuncCurveValue(sinFuncNoiseSetting2.sinFuncShakeScaleCurve, sinFuncNoiseSetting2.sinFuncSampleSpeedCurve, sinFuncNoiseSetting2.samplePhaseOnY, sinFuncNoiseSetting2.sinFuncSpeedMagnificationOnY, sinFuncNoiseSetting2.sinFuncMagnificationOnY, num2, ref _lastRotSinFuncSamplePosOnY);
					zero2.y += sinFuncCurveValue5;
				}
				if (sinFuncNoiseSetting2.useSinFuncOnZ)
				{
					float sinFuncCurveValue6 = GetSinFuncCurveValue(sinFuncNoiseSetting2.sinFuncShakeScaleCurve, sinFuncNoiseSetting2.sinFuncSampleSpeedCurve, sinFuncNoiseSetting2.samplePhaseOnZ, sinFuncNoiseSetting2.sinFuncSpeedMagnificationOnZ, sinFuncNoiseSetting2.sinFuncMagnificationOnZ, num2, ref _lastRotSinFuncSamplePosOnZ);
					zero2.z += sinFuncCurveValue6;
				}
			}
			state.RotationDelta *= Quaternion.Euler(zero2);
			_lastRotationDelta = Quaternion.Euler(zero2);
		}
		if (_shakeConfig.affectFov)
		{
			CameraShakeFovSettings shakeFovConfig = _shakeConfig.shakeFovConfig;
			if (shakeFovConfig.useFollowShake)
			{
				AnimationCurve followShake = shakeFovConfig.followShake;
				if (followShake.length > 0)
				{
					num += followShake.Evaluate(LifeTime) * num2;
				}
			}
			if (shakeFovConfig.usePerlinNoiseShake)
			{
				float perlinCurveValue7 = GetPerlinCurveValue(shakeFovConfig.perlinNoiseShakeScaleCurve, shakeFovConfig.perlinSampleSpeedCurve, 1f, 1f, num2, ref _lastRotPerlinSamplePosOnX);
				num += perlinCurveValue7;
			}
			if (shakeFovConfig.useSinFuncShake)
			{
				float sinFuncCurveValue7 = GetSinFuncCurveValue(shakeFovConfig.sinFuncShakeScaleCurve, shakeFovConfig.sinFuncSampleSpeedCurve, shakeFovConfig.startSamplePhase, 1f, 1f, num2, ref _lastRotSinFuncSamplePosOnX);
				num += sinFuncCurveValue7;
			}
			state.FovDelta = num;
			_lastFovDelta = num;
		}
		_lastLifeTime = LifeTime;
	}

	public override void Init(CameraEffectConfigBase config, float effectAttenuationCurveX, bool isAiming)
	{
		base.Init(config, effectAttenuationCurveX, isAiming);
		_shakeConfig = config as CameraShakeConfig;
		if (!(_shakeConfig == null))
		{
			NeedExitTime = _shakeConfig.needExitTime && _shakeConfig.GetExitLerpCurve() != null && _shakeConfig.GetExitLerpCurve().length > 0;
			EffectInit();
		}
	}
}
