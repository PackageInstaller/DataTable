using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("设置worldMap显隐/显示隐藏", 0)]
[Category("世界/通用/entity")]
[Description("设置worldMap显隐/显示隐藏")]
public class SetWorldMapVisible : WorldFlowNode
{
	[Name("隐藏原因", 0)]
	public EEntityHideSource reason = EEntityHideSource.BluePrintCommon;

	private FlowOutput m_Output;

	private ValueInput<int> m_WorldMapId;

	private ValueInput<bool> m_IsVisible;

	private bool m_IsSet;

	protected override void RegisterPorts()
	{
		m_WorldMapId = AddValueInput<int>("WorldMapId");
		m_IsVisible = AddValueInput<bool>("显示点，隐藏不点");
		m_Output = AddFlowOutput("out");
		AddFlowInput("in", Input);
	}

	private void Input(Flow flow)
	{
		m_IsSet = true;
		AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(m_IsVisible.value, AzurWorld.Instance.CurWorldId, m_WorldMapId.value, EEntityHideSource.BluePrintCommon);
		m_Output.Call(flow);
	}

	protected override void OnStop()
	{
		if (m_IsSet)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(!m_IsVisible.value, AzurWorld.Instance.CurWorldId, m_WorldMapId.value, EEntityHideSource.BluePrintCommon);
			m_IsSet = false;
		}
	}
}
