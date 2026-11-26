using UnityEngine.Events;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[DefaultExecutionOrder(999)]
[CanMultiModule]
public class WeatherAnimUpdater : WeatherBaseModule
{
	[Space(4f)]
	public UnityEvent<float> OnUpdateTime;

	protected override FunctionOutput output => null;

	protected override FunctionSetting setting => null;

	protected override FunctionSeason season => null;

	public override void UpdateOutput(WeatherTimes times)
	{
		OnUpdateTime?.Invoke(times.animTime);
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
		return 0;
	}
}
