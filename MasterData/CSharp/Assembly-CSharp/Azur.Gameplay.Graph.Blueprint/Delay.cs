using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("延迟执行", 0)]
[Category("世界/通用/工具")]
[Description("延迟执行")]
public class Delay : WorldFlowNode
{
	[Name("是否无视时停", 0)]
	public BBParameter<bool> ignoreWorldPause;

	private FlowInput m_Input;

	private FlowInput m_CancelInput;

	private FlowOutput m_Output;

	private ValueInput<float> m_DelayTime;

	private int m_Timer;

	public override string name => "延迟执行";

	protected override void RegisterPorts()
	{
		m_Input = AddFlowInput("In", OnInput);
		m_CancelInput = AddFlowInput("Cancel", OnCancelInput);
		m_Output = AddFlowOutput("Out");
		m_DelayTime = AddValueInput<float>("延迟时间(秒)");
	}

	private void OnInput(Flow f)
	{
		BBParameter<bool> bBParameter = ignoreWorldPause;
		if (bBParameter != null && bBParameter.value)
		{
			TimerMgr.instance.Stop(m_Timer);
			m_Timer = TimerMgr.instance.Once((float d) =>
			{
				TimerMgr.instance.Stop(m_Timer);
				m_Timer = 0;
				m_Output.Call(f);
			}, m_DelayTime.value);
		}
		else
		{
			AzurWorld.Instance.worldTimer.Stop(m_Timer);
			m_Timer = AzurWorld.Instance.worldTimer.Once((float d) =>
			{
				AzurWorld.Instance.worldTimer.Stop(m_Timer);
				m_Timer = 0;
				m_Output.Call(f);
			}, m_DelayTime.value);
		}
	}

	private void OnCancelInput(Flow f)
	{
		StopTimer();
	}

	protected override void OnStop()
	{
		StopTimer();
	}

	private void StopTimer()
	{
		BBParameter<bool> bBParameter = ignoreWorldPause;
		if (bBParameter != null && bBParameter.value)
		{
			TimerMgr.instance.Stop(m_Timer);
		}
		else
		{
			AzurWorld.Instance.worldTimer.Stop(m_Timer);
		}
		m_Timer = 0;
	}
}
