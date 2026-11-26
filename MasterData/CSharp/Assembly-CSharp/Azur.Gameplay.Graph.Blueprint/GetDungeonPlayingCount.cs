using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取副本场景数量", 0)]
[Category("世界/副本")]
[Description("获取副本有多少个场景玩法")]
public class GetDungeonPlayingCount : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("场景数量", GetMaxPlayingCount);
	}

	private int GetMaxPlayingCount()
	{
		return ((IDungeonManager)AzurWorld.DungeonMgr)?.GetMaxPlayingCount() ?? 0;
	}
}
