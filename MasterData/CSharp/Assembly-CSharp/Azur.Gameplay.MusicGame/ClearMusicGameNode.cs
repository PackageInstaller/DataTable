using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.MusicGame;

[Name("清理音乐节奏游戏数据", 0)]
[Category("世界/玩法")]
[Description("清理音乐节奏游戏数据")]
public class ClearMusicGameNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddFlowInput("In", Clear);
	}

	private void Clear(Flow flow)
	{
		AzurWorld.MusicGameMgr?.ClearCachedData();
	}
}
