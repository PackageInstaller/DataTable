namespace IQIGame.Rendering;

public class LocalWeather : WeatherRuntime
{
	protected override void OnEnabled()
	{
		Weather.Instance.AddLocalWeather(this);
	}

	protected override void OnDisabled()
	{
		Weather.Instance.RemoveLocalWeather(this);
	}
}
