using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Halo : BaseBattleCommandView<BattleCommand_Halo>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Halo;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null && !unit.disposed)
		{
			HaloViewComponent component = unit.GetComponent<HaloViewComponent>(ETComponentType.HaloViewComponent);
			if (command.parentHaloId == 0)
			{
				component?.AddHalo(command.haloId, (ETargetRelation)command.targetRelation, command.targetBuffId, (ECollisionType)command.shapeType, new LFloat(isUseRawVal: true, command.param1), new LFloat(isUseRawVal: true, command.param2), new LFloat(isUseRawVal: true, command.param3), new LFloat(isUseRawVal: true, command.param4), command.sourceBuffGuid);
			}
			else
			{
				component?.AddChildHalo(command.parentHaloId, command.haloId, (ETargetRelation)command.targetRelation, command.targetBuffId, (ECollisionType)command.shapeType, new LFloat(isUseRawVal: true, command.param1), new LFloat(isUseRawVal: true, command.param2), new LFloat(isUseRawVal: true, command.param3), new LFloat(isUseRawVal: true, command.param4));
			}
			ctrl.haloCtrl.MarkDirty();
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
