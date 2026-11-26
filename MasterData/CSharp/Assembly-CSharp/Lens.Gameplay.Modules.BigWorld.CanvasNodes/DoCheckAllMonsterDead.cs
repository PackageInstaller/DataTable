using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待大世界怪物全部死亡")]
[Name("等待大世界怪物全部死亡", 0)]
public class DoCheckAllMonsterDead : ActionTask
{
	private bool isAllLeave;

	protected override string info => "等待大世界怪物全部死亡";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		if (BattleManager.battleNormalCenter.GetNowBattleInfoList().Count == 0)
		{
			EndAction();
		}
		else
		{
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MonsterGroupFinalKill, OnAllLeave);
		}
	}

	private void OnAllLeave(EBattleEvents id, VarList args)
	{
		EndAction();
	}

	protected override void OnStop()
	{
		base.OnStop();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MonsterGroupFinalKill, OnAllLeave);
	}
}
