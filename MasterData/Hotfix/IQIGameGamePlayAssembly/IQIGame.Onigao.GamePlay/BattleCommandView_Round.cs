using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Round : BaseBattleCommandView<BattleCommand_Round>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Round;

	private int roundNum => command.roundNum;

	private List<int> turnQueue => command.turnQueue;

	private bool isEnd => command.isEnd;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (!isEnd)
		{
			await DelayTime(0.5f);
		}
		ctrl.data.roundNum = roundNum;
		ctrl.data.realRound = command.realRoundNum;
		if (!isEnd)
		{
			List<UnitView> units = ctrl.data.units;
			for (int i = 0; i < units.Count; i++)
			{
				units.get_Item(i)?.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent)?.OnRoundStart();
			}
			ctrl.bubbleController.ClearBubbleInRound();
		}
		MsgDispatcher.Broadcast(MsgEventType.BattleView_Round, roundNum);
		ctrl.turnCtrl.SyncAfterTurn(turnQueue, bRoundStart: true);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override string ToString()
	{
		return string.Format("{0}, 当前回合数: {1}", isEnd ? "回合结束" : "回合开始", roundNum);
	}
}
