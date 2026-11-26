using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置2.5D相机边界", 0)]
[Category("世界/通用/相机")]
[Description("设置2.5D相机边界")]
public class Set2DCameraBoundsNode : WorldFlowNode
{
	[Name("true添加，false移除", 0)]
	public BBParameter<bool> isAdd;

	[Name("边界", 0)]
	public BBParameter<Vector3> bound;

	private FlowOutput m_Out;

	private bool hasRun;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("设置完成");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		bool value = isAdd.value;
		Vector3 value2 = bound.value;
		if (value)
		{
			Fake2DCameraTacticsManager.AddBoundsPoint(value2);
		}
		else
		{
			Fake2DCameraTacticsManager.RemoveBoundsPoint(value2);
		}
		OnBlendComplete(f);
		hasRun = true;
	}

	private void OnBlendComplete(Flow f)
	{
		m_Out.Call(f);
	}
}
