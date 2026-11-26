using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("游戏内昼夜检查", 0)]
[Category("世界/通用/时间")]
[Description("游戏内得昼夜功能进行检查")]
public class CheckGameDayNight : WorldFlowNode
{
	[Name("处于时段", 0)]
	public BBParameter<string> m_dayType;

	[Name("选择输入时间", 0)]
	[GatherPortsCallback]
	public bool m_isInput;

	private ValueInput<int> m_valueInput;

	private FlowOutput m_flowIn;

	private FlowOutput m_flowOut;

	private FlowOutput m_flowNot;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_flowIn = AddFlowOutput("True");
		m_flowOut = AddFlowOutput("False");
		m_flowNot = AddFlowOutput("Error");
		if (m_isInput)
		{
			m_valueInput = AddValueInput<int>("Input Time");
		}
	}

	private void OnFlowInput(Flow flow)
	{
		int num = -10;
		num = ((!m_isInput) ? Mathf.FloorToInt(RealWeather.GetTimeOfDay() / 100f) : m_valueInput.value);
		EDayNightType nowDayNight = GetNowDayNight(num);
		if (nowDayNight.ToString() == m_dayType.value)
		{
			m_flowIn.Call(flow);
		}
		else if (nowDayNight == EDayNightType.Notime)
		{
			m_flowNot.Call(flow);
		}
		else
		{
			m_flowOut.Call(flow);
		}
	}

	private EDayNightType GetNowDayNight(int time)
	{
		if ((float)time < 0f)
		{
			return EDayNightType.Notime;
		}
		if ((float)time <= 6f || (float)time >= 18f)
		{
			return EDayNightType.Nighttime;
		}
		if ((float)time > 6f && (float)time < 18f)
		{
			return EDayNightType.Daytime;
		}
		return EDayNightType.Notime;
	}
}
