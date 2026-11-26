using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放美术镜头动画", 0)]
[Category("世界/通用/相机")]
[Description("根据Index进行创建")]
public class PlayArtCameraAnim : WorldFlowNode
{
	[InspectorName("配表Id")]
	public BBParameter<int> ConfigId;

	private ValueInput<Vector3> RootPos;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowOutput("Out", "Out");
		RootPos = AddValueInput<Vector3>("Root节点");
	}

	private void OnInput(Flow flow)
	{
	}
}
