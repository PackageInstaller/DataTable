using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WindOutput : FunctionOutput
{
	private static readonly int MotionsParams = Shader.PropertyToID("_MotionsParams");

	private static readonly int ConstantWind = Shader.PropertyToID("_ConstantWind");

	private static readonly int FlutterTex = Shader.PropertyToID("_FlutterTex");

	private static readonly int NoiseTex = Shader.PropertyToID("_NoiseTex");

	private static readonly int NoiseParams = Shader.PropertyToID("_NoiseParams");

	private static readonly int MotionFadeStart = Shader.PropertyToID("_MotionFadeStart");

	private static readonly int MotionFadeEnd = Shader.PropertyToID("_MotionFadeEnd");

	private static readonly int FlutterParams = Shader.PropertyToID("_FlutterParams");

	private static readonly int MotionsPowerParams = Shader.PropertyToID("_MotionsPowerParams");

	private static readonly int WindGlobalEnabled = Shader.PropertyToID("_WindGlobalEnabled");

	[Range(0f, 2f)]
	public float globalNoiseScale = 1f;

	[Range(0f, 2f)]
	public float globalNoiseSpeed = 1f;

	public float motionFadeDistance = 100f;

	[Range(0f, 2f)]
	public float bendPower = 1f;

	[Range(0f, 2f)]
	public float flutterPower = 1f;

	[Tooltip("Controls the speed of the motion flutter.")]
	[Range(0f, 2f)]
	public float flutterSpeed = 1f;

	[Range(0f, 1f)]
	public float windPower = 0.5f;

	public bool constantWindPower;

	[Range(0f, 1f)]
	public float windRandom;

	public WindCalibrationData calibrationData;

	public override void Mul(float mul)
	{
		globalNoiseScale *= mul;
		globalNoiseSpeed *= mul;
		motionFadeDistance *= mul;
		bendPower *= mul;
		flutterPower *= mul;
		flutterSpeed *= mul;
		windPower *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		WindOutput windOutput = output as WindOutput;
		globalNoiseScale += windOutput.globalNoiseScale * weight;
		globalNoiseSpeed += windOutput.globalNoiseSpeed * weight;
		motionFadeDistance += windOutput.motionFadeDistance * weight;
		bendPower += windOutput.bendPower * weight;
		flutterPower += windOutput.flutterPower * weight;
		flutterSpeed += windOutput.flutterSpeed * weight;
		windPower += windOutput.windPower * weight;
	}

	public override void Update(GameObject controller, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		WindSetting windSetting = setting as WindSetting;
		if (calibrationData.windZone == null)
		{
			WindZone componentInChildren = controller.GetComponentInChildren<WindZone>();
			if (componentInChildren == null)
			{
				GameObject gameObject = new GameObject("WindZone");
				windSetting.windZone = gameObject.AddComponent<WindZone>();
				gameObject.transform.SetParent(controller.transform);
			}
			else
			{
				windSetting.windZone = componentInChildren;
			}
			calibrationData.windZone = windSetting.windZone;
		}
		Vector3 forward = calibrationData.windZone.transform.forward;
		float z = windPower * calibrationData.windStrengthMul;
		Shader.SetGlobalVector(MotionsParams, new Vector4(forward.x, forward.z, z, windRandom));
		Shader.SetGlobalFloat(ConstantWind, constantWindPower ? 1 : 0);
		Shader.SetGlobalTexture(NoiseTex, windSetting.noiseTexture);
		Shader.SetGlobalTexture(FlutterTex, windSetting.flutterTexture);
		float w = calibrationData.bendStrength * bendPower;
		Shader.SetGlobalVector(NoiseParams, new Vector4(globalNoiseScale * calibrationData.noiseScaleMul, globalNoiseSpeed * calibrationData.noiseSpeedMul, 0f, w));
		Shader.SetGlobalFloat(MotionFadeStart, (motionFadeDistance + 0.01f) * 0.5f);
		Shader.SetGlobalFloat(MotionFadeEnd, motionFadeDistance + 0.01f);
		Shader.SetGlobalVector(MotionsPowerParams, new Vector4(bendPower, flutterPower, 0f, 0f));
		Shader.SetGlobalVector(FlutterParams, new Vector4(flutterPower, flutterSpeed, 1f, 0f));
		Shader.SetGlobalFloat(WindGlobalEnabled, calibrationData.windEnabled);
	}
}
