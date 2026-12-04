using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_HaloStop : BaseBattleCommandView<BattleCommand_HaloStop>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.HaloStop;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null && !unit.disposed)
		{
			HaloViewComponent component = unit.GetComponent<HaloViewComponent>(ETComponentType.HaloViewComponent);
			if (command.parentHaloId == 0)
			{
				component?.RemoveHalo(command.haloId);
			}
			else
			{
				component?.RemoveChildHalo(command.parentHaloId, command.haloId);
			}
			ctrl.haloCtrl.MarkDirty();
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
