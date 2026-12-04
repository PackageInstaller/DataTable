using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
public abstract class WeatherRuntime : MonoBehaviour
{
	public GameRender.WeatherType WeatherType;

	public int priority;

	public Color color = Color.white;

	public float Range = 5f;

	public float Length = 60f;

	[Range(0f, 1023f)]
	public int Density = 1023;

	[Range(0f, 10f)]
	public float Speed = 8f;

	public Vector3 Offset = new Vector3(0f, 0f, 3f);

	public Vector3 Scale = Vector3.one;

	[Range(-1f, 1f)]
	public float Angle;

	private void OnEnable()
	{
		OnEnabled();
	}

	private void OnDisable()
	{
		OnDisabled();
	}

	protected abstract void OnEnabled();

	protected abstract void OnDisabled();

	public void SetWeather(GameRender.WeatherType type)
	{
		WeatherType = type;
	}

	public void SetWeather(int type)
	{
		WeatherType = (GameRender.WeatherType)type;
	}
}
