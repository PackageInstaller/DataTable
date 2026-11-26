using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("告知服务器人物状态变化【已经废弃】")]
[Name("告知服务器人物状态变化【已经废弃】", 0)]
public class ServerPlayerBattleStateChange : ActionTask
{
	[Name("是否进站", 0)]
	public bool isEnterBattle;

	protected override string info
	{
		get
		{
			if (!isEnterBattle)
			{
				return "玩家出战 【已经废弃】";
			}
			return "玩家进战";
		}
	}

	protected override void OnExecute()
	{
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
