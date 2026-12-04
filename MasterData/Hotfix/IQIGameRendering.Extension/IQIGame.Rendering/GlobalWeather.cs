using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
public class GlobalWeather : WeatherRuntime
{
	[Range(0f, 1f)]
	public float Height = 1f;

	[Range(0f, 4f)]
	public float Cover;

	[Range(-1f, 1f)]
	public float WindDirectionX;

	[Range(-1f, 1f)]
	public float WindDirectionY;

	public float WindIntensity;

	public float WindLength;

	public float WindSpeed;

	protected override void OnEnabled()
	{
		Weather.Instance.SetGloabalWeather(this);
	}

	protected override void OnDisabled()
	{
		Weather.Instance.RemoveGlobalWeather(this);
	}
}
