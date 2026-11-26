using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取游戏内得昼夜", 0)]
[Category("世界/通用/时间")]
[Description("游戏内得昼夜功能进行检查[18 - 06为夜间][07 - 17为昼间]")]
public class GetGameDayNight : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("Get DayNight Type", GetNowDayNight);
	}

	private EDayNightType GetNowDayNight()
	{
		float num = RealWeather.GetTimeOfDay() / 100f;
		if (num < 0f)
		{
			return EDayNightType.Notime;
		}
		if (num <= 6f || num >= 18f)
		{
			return EDayNightType.Nighttime;
		}
		if (num > 6f && num < 18f)
		{
			return EDayNightType.Daytime;
		}
		return EDayNightType.Notime;
	}
}
