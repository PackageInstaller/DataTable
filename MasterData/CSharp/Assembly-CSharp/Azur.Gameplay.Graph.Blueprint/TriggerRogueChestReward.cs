using Azur.Gameplay.Rogue;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("肉鸽 触发肉鸽宝箱领奖", 0)]
[Category("世界/肉鸽")]
[Description("肉鸽 从dungeon表中读取当前肉鸽房间胜利/失败条件的配置值")]
public class TriggerRogueChestReward : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		AzurWorld.rogueMgr.Dispatch(ERogueEvent.ReqGetChestReward);
	}
}
