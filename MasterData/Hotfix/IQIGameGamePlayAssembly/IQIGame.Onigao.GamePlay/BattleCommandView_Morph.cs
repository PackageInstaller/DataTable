using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Morph : BaseBattleCommandView<BattleCommand_Morph>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Morph;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).Stop();
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (command.active)
		{
			await component.Morph(command.resName, command.entityType);
		}
		else
		{
			await component.RemoveMorph(command.resName);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
