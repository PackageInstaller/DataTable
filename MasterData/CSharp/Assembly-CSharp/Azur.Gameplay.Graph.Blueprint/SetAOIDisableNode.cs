using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("开启/关闭 AOI禁用功能", 0)]
[Category("世界/通用/大世界")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n在需要释放性能的场合中开启/关闭AOI禁用功能")]
public class SetAOIDisableNode : WorldFlowNode
{
	private FlowOutput m_On;

	private FlowOutput m_Off;

	private bool m_HasSetAOIDisable;

	protected override void RegisterPorts()
	{
		AddFlowInput("Disable AOI", OnInputDisableAOI);
		AddFlowInput("Enable AOI", OnInputEnableAOI);
		m_On = AddFlowOutput("On");
		m_Off = AddFlowOutput("Off");
	}

	protected override void OnStart()
	{
		m_HasSetAOIDisable = false;
	}

	protected override void OnStop()
	{
		if (m_HasSetAOIDisable)
		{
			SetAllDisable(allDisable: false);
		}
	}

	private void OnInputEnableAOI(Flow f)
	{
		SetAllDisable(allDisable: false);
		m_On.Call(f);
	}

	private void OnInputDisableAOI(Flow f)
	{
		SetAllDisable(allDisable: true);
		m_Off.Call(f);
	}

	private void SetAllDisable(bool allDisable)
	{
		AzurWorld.AOI?.BlockBattleItemShow(allDisable);
		if (allDisable)
		{
			m_HasSetAOIDisable = true;
		}
		else
		{
			m_HasSetAOIDisable = false;
		}
	}
}
