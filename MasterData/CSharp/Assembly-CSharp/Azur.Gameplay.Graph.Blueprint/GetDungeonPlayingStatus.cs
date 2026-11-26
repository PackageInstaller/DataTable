using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取当前玩法的状态", 0)]
[Category("世界/副本")]
[Description("当前玩法的状态，通关还是没通关")]
public class GetDungeonPlayingStatus : WorldFlowNode
{
	private CampaignSceneStatusType m_playingStatus;

	protected override void RegisterPorts()
	{
		FlowOutput _o = AddFlowOutput("Out");
		AddValueOutput("玩法状态", () => m_playingStatus);
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			m_playingStatus = dungeonMgr.GetCurrentDungeonPlayingStatus();
			status = Status.Success;
			_o.Call(f);
		});
	}
}
