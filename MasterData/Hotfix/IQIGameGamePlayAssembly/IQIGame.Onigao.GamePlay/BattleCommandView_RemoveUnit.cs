using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_RemoveUnit : BaseBattleCommandView<BattleCommand_RemoveUnit>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.RemoveUnit;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null)
		{
			ctrl.RemoveUnit(unit).Forget();
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
