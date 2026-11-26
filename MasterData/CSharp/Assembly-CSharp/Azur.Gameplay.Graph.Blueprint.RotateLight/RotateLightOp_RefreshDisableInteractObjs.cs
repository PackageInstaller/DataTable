using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable.RotateLight;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Color("007979")]
[Name("旋转光线机关 刷新禁用物件id列表", 0)]
[Category("世界/玩法")]
[Description("")]
public class RotateLightOp_RefreshDisableInteractObjs : BasePlayableFlowNode
{
	[Name("禁用交互的物件id", 0)]
	public BBParameter<List<int>> disableInteractObjIds;

	private FlowOutput m_Out;

	private RotateLightModule m_Module;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowIn(Flow f)
	{
		if (m_Module == null)
		{
			m_Module = GetOrAddModule<RotateLightModule>();
		}
		m_Module.RefreshDisableObjs(disableInteractObjIds?.value);
		m_Out.Call(f);
	}
}
