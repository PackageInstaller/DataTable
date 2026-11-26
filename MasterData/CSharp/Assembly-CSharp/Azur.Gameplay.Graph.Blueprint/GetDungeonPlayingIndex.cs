using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取当前场景索引", 0)]
[Category("世界/副本")]
[Description("获取当前所在场景在副本第几个场景")]
public class GetDungeonPlayingIndex : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("当前场景index", GetCurrentPlayingIndex);
	}

	private int GetCurrentPlayingIndex()
	{
		return ((IDungeonManager)AzurWorld.DungeonMgr)?.GetCurrentPlayingIndex() ?? 0;
	}
}
