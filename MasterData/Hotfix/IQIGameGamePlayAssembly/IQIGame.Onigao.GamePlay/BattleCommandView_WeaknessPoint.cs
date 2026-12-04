using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_WeaknessPoint : BaseBattleCommandView<BattleCommand_WeaknessPoint>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.WeaknessPoint;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			unit.weaknessPoint = command.point;
			MsgDispatcher.Broadcast(MsgEventType.BattleView_WeaknessPoint, unit);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
