using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_AddSkill : BaseBattleCommandView<BattleCommand_AddSkill>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.AddSkill;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
			if (command.add)
			{
				component.AddSkill(command.skillID, command.lv, command.baseSkill);
			}
			else
			{
				component.RemoveSkill(command.skillID);
			}
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
