using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("出生点位覆写", 0)]
[Category("WorldNodes/Functions/PuzzleOperation")]
[Description("出生点位覆写")]
public class PlayableOverrideBornPos : FlowNode
{
	[Name("记录 Or 消除", 0)]
	public bool Record = true;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		if (Record)
		{
			RecordOverrideBornPos();
		}
		else
		{
			DeleteOverrideBornPos();
		}
	}

	private void RecordOverrideBornPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstSightsee, 0uL, (int errCode, object obj) =>
		{
			m_Out.Call(default);
		});
	}

	private void DeleteOverrideBornPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstNormal, 0uL, null);
	}
}
