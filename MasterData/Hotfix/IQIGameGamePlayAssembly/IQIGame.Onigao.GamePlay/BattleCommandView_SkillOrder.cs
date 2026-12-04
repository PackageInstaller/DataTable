using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillOrder : BaseBattleCommandView<BattleCommand_SkillOrder>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillOrder;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		unit?.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent)?.SetSkillOrder(command.skillOrder);
	}
}
