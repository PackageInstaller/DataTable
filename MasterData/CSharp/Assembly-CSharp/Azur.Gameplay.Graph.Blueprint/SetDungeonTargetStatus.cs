using Azur.Gameplay.Dungeon;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本目标状态", 0)]
[Category("世界/副本")]
[Description("修改副本内目标状态")]
public class SetDungeonTargetStatus : WorldFlowNode
{
	[Name("目标索引", 0)]
	public BBParameter<int> index;

	[Name("目标状态", 0)]
	public EChallengeState state;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager();
			if (dungeonPlayingManager == null)
			{
				o.Call(f);
			}
			else
			{
				IDungeonComponent component = dungeonPlayingManager.GetComponent(EDungeonComponentType.DungeonTarget);
				if (component == null)
				{
					o.Call(f);
				}
				else
				{
					DungeonTargetSetStatus dungeonTargetSetStatus = ClassManager.Get<DungeonTargetSetStatus>();
					dungeonTargetSetStatus.index = index.GetValue();
					dungeonTargetSetStatus.state = state;
					component.Refresh(dungeonTargetSetStatus);
					ClassManager.Free(dungeonTargetSetStatus);
					o.Call(f);
				}
			}
		});
	}
}
