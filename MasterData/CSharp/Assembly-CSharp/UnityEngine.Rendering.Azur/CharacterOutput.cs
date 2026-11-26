using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CharacterOutput : FunctionOutput
{
	[ColorUsage(false, true)]
	public Color upperbound;

	[ColorUsage(false, true)]
	public Color lowerbound;

	[ColorUsage(false, true)]
	public Color lightColorCh;

	public float darkSideValueCh;

	private static readonly int _UpperBound = Shader.PropertyToID("_Weather_UpperBound");

	private static readonly int _LowerBound = Shader.PropertyToID("_Weather_LowerBound");

	private static readonly int _LightColorCh = Shader.PropertyToID("_Weather_lightColorCh");

	private static readonly int _DarkSideValueCh = Shader.PropertyToID("_Weather_DarkSideValueCh");

	private static readonly int _UseCharacterWeatherAdjust = Shader.PropertyToID("_UseCharacterWeatherAdjust");

	public override void Mul(float mul)
	{
		upperbound *= mul;
		lowerbound *= mul;
		lightColorCh *= mul;
		darkSideValueCh *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		CharacterOutput characterOutput = output as CharacterOutput;
		upperbound += characterOutput.upperbound * weight;
		lowerbound += characterOutput.lowerbound * weight;
		lightColorCh += characterOutput.lightColorCh * weight;
		darkSideValueCh += characterOutput.darkSideValueCh * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		Shader.SetGlobalColor(_UpperBound, upperbound);
		Shader.SetGlobalColor(_LowerBound, lowerbound);
		int value = ((setting as CharacterSetting).useCharacterWeatherAdjust ? 1 : 0);
		Shader.SetGlobalInt(_UseCharacterWeatherAdjust, value);
		Shader.SetGlobalColor(_LightColorCh, lightColorCh);
		Shader.SetGlobalFloat(_DarkSideValueCh, darkSideValueCh);
	}
}
