using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class WeatherFog : WeatherBaseModule
{
	public delegate void CallbackFunction(ref FogOutput fogOutput);

	[SerializeField]
	public FogSetting m_setting = new FogSetting();

	[SerializeField]
	private FogOutput m_output = new FogOutput();

	[SerializeField]
	[NonReorderable]
	public List<FogTheme> m_themes = new List<FogTheme>();

	private FogVolume _fogVolume;

	protected override FunctionOutput output => m_output;

	protected override FunctionSetting setting => m_setting;

	protected override FunctionSeason season => null;

	public event CallbackFunction calibration;

	public override void UpdateOutput(WeatherTimes time)
	{
		m_output.Update(gameObject, m_setting, time, isNull);
	}

	public override void OnRegisterComponents(RealWeatherController ctrl)
	{
		ctrl.RegisterVolumeComponent<FogVolume>(out _fogVolume);
		UpdateVolume();
	}

	private void EnableOverride(FogVolume v)
	{
		v.isEnabled.Override(x: true);
		v.skybox.overrideState = true;
		v.volumetricLighting.overrideState = true;
		v.multiScattering.overrideState = true;
		v.fogStrength.overrideState = true;
		v.distance.overrideState = true;
		v.distance2.overrideState = true;
		v.baseHeight.overrideState = true;
		v.expHeight.overrideState = true;
		v.heightFogBaseOffset.overrideState = true;
		v.heightFogExpOffset.overrideState = true;
		v.anisoForward.overrideState = true;
		v.anisoBackward.overrideState = true;
		v.forwardIntensity.overrideState = true;
		v.backwardIntensity.overrideState = true;
		v.aniso2.overrideState = true;
		v.intensity2.overrideState = true;
		v.useSimpleFog.overrideState = true;
		v.simpleFogThreshold.overrideState = true;
		v.simpleFogWidth.overrideState = true;
		v.simpleFogIntensity.overrideState = true;
		v.sunFogIntensity.overrideState = true;
		v.colorBlendParams.overrideState = true;
		v.fogColorFar.overrideState = true;
		v.fogColorNear.overrideState = true;
		v.fogHeightColorFar.overrideState = true;
		v.fogHeightColorNear.overrideState = true;
		v.sunColor.overrideState = true;
		v.useDither.overrideState = true;
		v.blurSigma1.overrideState = true;
		v.blurSigma2.overrideState = true;
		v.noiseTex.overrideState = true;
		v.noiseScale.overrideState = true;
		v.noiseVelocity.overrideState = true;
		v.skybox.value = true;
		v.volumetricLighting.value = true;
		v.multiScattering.value = false;
		v.enableHeightColorBlend.overrideState = true;
		v.enableHeightColorBlend.value = false;
		v.startDistance.overrideState = true;
		v.fogDensityBlendDistance.overrideState = true;
		v.tex_Dithers.overrideState = true;
		v.useSkyboxSetting.overrideState = true;
		v.skyboxFogHeightFactor.overrideState = true;
		v.separateSunCover.overrideState = true;
	}

	public override void UpdateVolume()
	{
		if ((object)_fogVolume != null)
		{
			_fogVolume.active = m_setting.useFog && m_output.runtimeActive;
			if (m_setting.useFog && m_output.runtimeActive)
			{
				EnableOverride(_fogVolume);
				_fogVolume.skybox.value = m_setting.drawInSkyboxPass;
				_fogVolume.multiScattering.value = m_setting.multiScattering;
				_fogVolume.useSkyboxSetting.value = m_setting.useSkyboxSetting;
				_fogVolume.fogStrength.value = m_setting.fogStrength;
				_fogVolume.anisoForward.value = m_setting.anisoForward;
				_fogVolume.anisoBackward.value = m_setting.anisoBackward;
				_fogVolume.forwardIntensity.value = m_setting.forwardIntensity;
				_fogVolume.aniso2.value = m_setting.aniso2;
				_fogVolume.intensity2.value = m_setting.intensity2;
				_fogVolume.backwardIntensity.value = m_setting.backwardIntensity;
				_fogVolume.useSimpleFog.value = m_setting.useSimpleFog;
				_fogVolume.simpleFogThreshold.value = m_setting.simpleFogThreshold;
				_fogVolume.simpleFogWidth.value = m_setting.simpleFogWidth;
				_fogVolume.simpleFogIntensity.value = m_setting.simpleFogIntensity;
				_fogVolume.colorBlendParams.value = m_setting.colorBlendParams;
				_fogVolume.enableHeightColorBlend.value = m_setting.enableHeightColorBlend;
				_fogVolume.useDither.value = m_setting.useDither;
				_fogVolume.blurSigma1.value = m_setting.blurSigma1;
				_fogVolume.blurSigma2.value = m_setting.blurSigma2;
				_fogVolume.noiseTex.overrideState = m_setting.useNoiseTex;
				_fogVolume.noiseScale.value = m_setting.noiseScale;
				_fogVolume.noiseVelocity.value = m_setting.noiseVelocity;
				_fogVolume.noiseTex.overrideState = m_setting.useNoiseTex;
				_fogVolume.noiseTex.value = m_setting.texNoise;
				_fogVolume.tex_Dithers.value = m_setting.texDither;
				_fogVolume.fogDensityBlendDistance.value = m_setting.fogDensityBlendDistance;
				_fogVolume.useSkyboxSetting.value = m_setting.useSkyboxSetting;
				_fogVolume.separateSunCover.value = m_setting.separateSunCover;
				_fogVolume.distance.value = m_output.distance;
				_fogVolume.distance2.value = (m_setting.useDistance2 ? m_output.distance2 : m_output.distance);
				_fogVolume.baseHeight.value = m_output.baseHeight;
				_fogVolume.expHeight.value = m_output.expHeight;
				_fogVolume.heightFogBaseOffset.value = m_output.heightColorBaseOffset;
				_fogVolume.heightFogExpOffset.value = m_output.heightColorExpOffset;
				_fogVolume.fogColorFar.value = m_output.fogColorFar;
				_fogVolume.fogColorNear.value = m_output.fogColorNear;
				_fogVolume.fogHeightColorFar.value = m_output.fogHeightColorFar;
				_fogVolume.fogHeightColorNear.value = m_output.fogHeightColorNear;
				_fogVolume.sunColor.value = m_output.sunColor;
				_fogVolume.sunFogIntensity.value = m_output.sunFogIntensity;
				_fogVolume.startDistance.value = m_output.startDistance;
				_fogVolume.skyboxFogHeightFactor.value = m_output.skyboxFogHeightFactor;
			}
		}
	}

	public override FunctionTheme AddTheme(string title)
	{
		FogTheme fogTheme = new FogTheme();
		m_themes.Add(fogTheme);
		return fogTheme;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
		if (theme != null)
		{
			m_themes.Remove(theme as FogTheme);
		}
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = ((m_themes.Count > 0) ? m_themes.get_Item(i) : null);
		return m_themes.Count;
	}

	public override void OnCalibration()
	{
		if (calibration != null)
		{
			calibration(ref m_output);
		}
	}
}
