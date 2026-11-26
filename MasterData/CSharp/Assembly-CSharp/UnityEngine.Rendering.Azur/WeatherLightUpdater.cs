namespace UnityEngine.Rendering.Azur;

public class WeatherLightUpdater : WeatherBaseModule
{
	protected override FunctionSetting setting { get; }

	protected override FunctionOutput output { get; }

	protected override FunctionSeason season { get; }

	private void Awake()
	{
		enabled = false;
	}

	public override FunctionTheme AddTheme(string title)
	{
		return null;
	}

	public override void RemoveTheme(FunctionTheme theme)
	{
	}

	public override int TryGetTheme(int i, out FunctionTheme theme)
	{
		theme = null;
		return i;
	}
}
