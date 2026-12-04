using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Turn : BaseBattleCommandView<BattleCommand_Turn>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Turn;

	private List<int> turnQueue => command.turnQueue;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (command.isEnd)
		{
			MsgDispatcher.Broadcast(MsgEventType.BattleView_TurnEnd, executorID);
			return;
		}
		BattleRenderTurnController rTurnCtrl = ctrl.turnCtrl;
		if (rTurnCtrl.current != null && rTurnCtrl.current != unit)
		{
			await DelayTime(0f);
		}
		ctrl.cameraCtrl.CameraOnSelectCharacter(unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent));
		if (unit.unitType == EUnitType.Hero && unit.teamIndex == 0)
		{
			CfgSkin cfgSkin = TableCenter.skin.Get(unit.skinID);
			if (cfgSkin.BattleBubbleHeroMove.Count > 0)
			{
				if (cfgSkin.BattleBubbleHeroMove.Count < 2 || !ctrl.nervousController.isNervous)
				{
					ctrl.bubbleController.ShowBubble(cfgSkin.BattleBubbleHeroMove.get_Item(0), unit);
				}
				else if (ctrl.nervousController.isNervous)
				{
					ctrl.bubbleController.ShowBubble(cfgSkin.BattleBubbleHeroMove.get_Item(1), unit);
				}
			}
		}
		await DelayTime(0.5f);
		rTurnCtrl.SetCurrent(executorID);
		rTurnCtrl.SyncAfterTurn(turnQueue, bRoundStart: false);
		MsgDispatcher.Broadcast(MsgEventType.BattleView_Turn, executorID);
		rTurnCtrl.turnFirstPart = true;
	}

	public override void Free()
	{
		turnQueue.Clear();
		ClassPool.Put(this);
	}
}
