using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_ChargeStop : BaseBattleCommandView<BattleCommand_ChargeStop>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.ChargeStop;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		unit.GetComponent<ChargeViewComponent>(ETComponentType.ChargeViewComponent)?.ChargeStop();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
