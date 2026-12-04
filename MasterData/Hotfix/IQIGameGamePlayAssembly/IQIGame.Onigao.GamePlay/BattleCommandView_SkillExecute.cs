using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillExecute : BaseBattleCommandView<BattleCommand_SkillExecute>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillExecute;

	public override uint MaxStore => 10u;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit != null && unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).TryGetSkill(command.skillID, out var skill))
		{
			skill.executeCount = command.executeCount;
			if (!command.isTrigger && skill.norCd > 0)
			{
				skill.cd = skill.norCd;
			}
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
