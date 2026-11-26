using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取游戏内时间", 0)]
[Category("世界/通用/时间")]
[Description("获取游戏内得时间（小时）")]
public class GetGameTime : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("Get Game Time Hour", GetNowTime);
		AddValueOutput("Get Game Time Minute", GetNowMinute);
	}

	private int GetNowTime()
	{
		return Mathf.FloorToInt(RealWeather.GetTimeOfDay() / 100f);
	}

	private int GetNowMinute()
	{
		return Mathf.FloorToInt((RealWeather.GetTimeOfDay() / 100f - (float)GetNowTime()) * 60f);
	}
}
