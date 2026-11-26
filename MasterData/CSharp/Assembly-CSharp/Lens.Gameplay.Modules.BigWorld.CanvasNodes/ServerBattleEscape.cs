using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("告知服务器逃跑(玩家退戰)")]
[Name("告知服务器逃跑(玩家退戰)", 0)]
public class ServerBattleEscape : ActionTask
{
	protected override string info => "告知服务器逃跑(玩家退戰)";

	protected override void OnExecute()
	{
		if (!TaskStoryBattleCoordinator.ShouldSuppressNormalBattleEscapeRequest(out var _, out var _))
		{
			WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		}
		if (BattleManager.battleNormalCenter.GetNowBattleInfoList().Count == 0)
		{
			EndAction();
		}
		else
		{
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MonsterGroupFinalOut, OnCallback);
		}
	}

	private void OnCallback(EBattleEvents id, VarList args)
	{
		EndAction();
	}

	protected override void OnUpdate()
	{
		if (BattleManager.battleNormalCenter.GetNowBattleInfoList().Count == 0)
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MonsterGroupFinalOut, OnCallback);
	}
}
