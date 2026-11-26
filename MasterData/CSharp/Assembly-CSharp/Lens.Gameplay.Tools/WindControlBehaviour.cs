using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class WindControlBehaviour : PlayableBehaviour
{
	[Header("整体风场开关")]
	public bool enableGlobalWindControl;

	public bool globalWindEnabled = true;

	[Header("风力设定控制开关")]
	public bool enableSettingControl;

	[Range(0f, 2f)]
	public float noiseScaleMul = 1f;

	[Range(0f, 2f)]
	public float noiseSpeedMul = 1f;

	[Range(0f, 2f)]
	public float windStrengthMul = 1f;

	[Range(0f, 1f)]
	public float bendStrength;

	[Header("WindZone组件控制开关")]
	public bool enableZoneControl;

	[Range(-360f, 360f)]
	public float windZoneDirection;

	private WeatherWind _windComp;

	private bool _isActive;

	private void OnCalibration(ref WindCalibrationData data)
	{
		if (enableGlobalWindControl && !globalWindEnabled)
		{
			data.windEnabled = 0f;
			return;
		}
		if (enableSettingControl)
		{
			data.noiseScaleMul = noiseScaleMul;
			data.noiseSpeedMul = noiseSpeedMul;
			data.windStrengthMul = windStrengthMul;
			data.bendStrength = bendStrength;
		}
		if (enableZoneControl)
		{
			data.windZone.transform.localEulerAngles = new Vector3(0f, windZoneDirection, 0f);
		}
	}

	private void TryBindWind()
	{
		WeatherWind weatherWind = RealWeather.GetWeatherModuleByGroup<WeatherWind>(EWeatherGroup.Scene) as WeatherWind;
		if (!(weatherWind == null) && !(weatherWind == _windComp))
		{
			UnbindWind();
			_windComp = weatherWind;
			_windComp.calibration += OnCalibration;
		}
	}

	private void UnbindWind()
	{
		if (!(_windComp == null))
		{
			_windComp.calibration -= OnCalibration;
			_windComp = null;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		_isActive = true;
		TryBindWind();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		_isActive = false;
		UnbindWind();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (_isActive)
		{
			if (RealWeather.GetWeatherModuleByGroup<WeatherWind>(EWeatherGroup.Scene) as WeatherWind != _windComp)
			{
				TryBindWind();
			}
			RealWeather.getCurrentWeatherController().TickWeatherModules(0f);
		}
	}
}
