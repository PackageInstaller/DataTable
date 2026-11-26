using System;
using Cinemachine;
using UnityEngine;

namespace Gameplay.Utility.CinemachineExtensions;

[AddComponentMenu("")]
[ExecuteAlways]
[SaveDuringPlay]
public class CinemachineCameraShake : CinemachineExtension
{
	public enum ShakeMode
	{
		Random,
		Noise,
		Sine,
		None
	}

	public ShakeMode mode = ShakeMode.None;

	public float amplitude = 1f;

	public float frequency = 1f;

	public float shakeTime;

	public Vector3 positionAmplitude;

	public Vector3 positionFrequency;

	public Vector3 rotationAmplitude;

	public Vector3 rotationFrequency;

	public Vector3 offset;

	public bool updateNotByTime;

	private float _time;

	protected override void OnEnable()
	{
		base.OnEnable();
		ResetTime();
	}

	public void ResetTime()
	{
		_time = 0f;
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage != CinemachineCore.Stage.Noise || mode == ShakeMode.None)
		{
			return;
		}
		if (!updateNotByTime)
		{
			if (deltaTime < 0f)
			{
				deltaTime = Time.deltaTime;
			}
			if (!(_time <= shakeTime))
			{
				return;
			}
			_time += deltaTime;
		}
		else
		{
			_time += deltaTime;
		}
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		switch (mode)
		{
		case ShakeMode.Random:
		{
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			zero.x = Mathf.Clamp(insideUnitSphere.x * positionAmplitude.x, 0f - amplitude, amplitude);
			zero.y = Mathf.Clamp(insideUnitSphere.y * positionAmplitude.y, 0f - amplitude, amplitude);
			zero.z = Mathf.Clamp(insideUnitSphere.x * positionAmplitude.z, 0f - amplitude, amplitude);
			zero2.x = Mathf.Clamp(insideUnitSphere.x * rotationAmplitude.x, 0f - amplitude, amplitude);
			zero2.y = Mathf.Clamp(insideUnitSphere.y * rotationAmplitude.y, 0f - amplitude, amplitude);
			zero2.z = Mathf.Clamp(insideUnitSphere.x * rotationAmplitude.z, 0f - amplitude, amplitude);
			break;
		}
		case ShakeMode.Sine:
		{
			float num4 = Mathf.Sin(_time * frequency * MathF.PI * 2f);
			zero.x = Mathf.Clamp(num4 * positionAmplitude.x, 0f - amplitude, amplitude);
			zero.y = Mathf.Clamp(num4 * positionAmplitude.y, 0f - amplitude, amplitude);
			zero.z = Mathf.Clamp(num4 * positionAmplitude.z, 0f - amplitude, amplitude);
			zero2.x = Mathf.Clamp(num4 * rotationAmplitude.x, 0f - amplitude, amplitude);
			zero2.y = Mathf.Clamp(num4 * rotationAmplitude.y, 0f - amplitude, amplitude);
			zero2.z = Mathf.Clamp(num4 * rotationAmplitude.z, 0f - amplitude, amplitude);
			break;
		}
		case ShakeMode.Noise:
		{
			float num = Mathf.PerlinNoise(_time * frequency, 0f) - 0.5f;
			float num2 = Mathf.PerlinNoise(0f, _time * frequency) - 0.5f;
			float num3 = Mathf.PerlinNoise(_time * frequency, _time * frequency) - 0.5f;
			zero.x = Mathf.Clamp(num * positionAmplitude.x, 0f - amplitude, amplitude);
			zero.y = Mathf.Clamp(num2 * positionAmplitude.y, 0f - amplitude, amplitude);
			zero.z = Mathf.Clamp(0.5f * positionAmplitude.z, 0f - amplitude, amplitude);
			zero2.x = Mathf.Clamp(num * rotationAmplitude.x, 0f - amplitude, amplitude);
			zero2.y = Mathf.Clamp(num2 * rotationAmplitude.y, 0f - amplitude, amplitude);
			zero2.z = Mathf.Clamp(num3 * rotationAmplitude.z, 0f - amplitude, amplitude);
			break;
		}
		}
		state.PositionCorrection += zero;
		state.OrientationCorrection *= Quaternion.Euler(zero2);
	}
}
