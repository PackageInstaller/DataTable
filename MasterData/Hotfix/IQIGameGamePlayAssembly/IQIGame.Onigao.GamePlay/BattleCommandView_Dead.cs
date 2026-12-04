using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Dead : BaseBattleCommandView<BattleCommand_Dead>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Dead;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit == null)
		{
			return;
		}
		await base.OnPlayUpdate(unit);
		if (command.deadState == 1)
		{
			DeadViewComponent component = unit.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent);
			if (component != null)
			{
				component.Relive();
				unit.DeleteComponent(ETComponentType.DeadViewComponent);
			}
		}
		else
		{
			unit.AddComponent<DeadViewComponent>(ETComponentType.DeadViewComponent).Initialize(command.deadState == 2);
		}
		ctrl.haloCtrl?.MarkDirty();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
