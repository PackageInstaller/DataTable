using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_HaloRotate : BaseBattleCommandView<BattleCommand_HaloRotate>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.HaloRotate;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null && !unit.disposed && (unit.GetComponent<HaloViewComponent>(ETComponentType.HaloViewComponent)?.SetMainHaloAngle(command.haloId, new LFloat(isUseRawVal: true, command.targetAngle)) ?? false))
		{
			ctrl.haloCtrl.MarkDirty();
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
