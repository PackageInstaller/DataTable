using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("是否有坐骑", 0)]
[Category("WorldCommon/Variables/GetData")]
[Description("是否有坐骑")]
public class HasAnyMount : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput m_becameTrue;

	private FlowOutput m_becameFalse;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		m_becameTrue = AddFlowOutput("True");
		m_becameFalse = AddFlowOutput("False");
	}

	private void OnInput(Flow f)
	{
		if (Check())
		{
			m_becameTrue.Call(default);
		}
		else
		{
			m_becameFalse.Call(default);
		}
	}

	public bool Check()
	{
		return !AzurWorld.mountMgr.GetIsRouletteEmpty();
	}
}
