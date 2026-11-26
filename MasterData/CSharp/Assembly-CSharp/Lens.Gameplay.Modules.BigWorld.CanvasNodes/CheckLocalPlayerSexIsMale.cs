using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查当前玩家选择的性别是否为男(仅用于单人)", 0)]
[Category("Entity/检查当前玩家选择的性别是否为男(仅用于单人)")]
public class CheckLocalPlayerSexIsMale : ConditionTask
{
	protected override string info => "检查当前玩家选择的性别是否为男(仅用于单人)";

	protected override bool OnCheck()
	{
		return AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male;
	}
}
