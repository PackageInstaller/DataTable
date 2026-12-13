using System.Linq;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSkillConfirm : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (Grid2D._0024afb(_1.TargetGrid, Grid2D.Null) && Grid2D._0024ZEb(_1, _1.TargetGrid))
		{
			if (!(_1.CastSkillInfo is ActorSkillTeleport actorSkillTeleport))
			{
				return;
			}
			if (actorSkillTeleport._0024RgA(_1.SkillTarget).ToList().Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1))
				.m_selectable)
			{
				_1.StartCastSkill();
			}
		}
		if (Grid2D._0024ZEb(_1.TargetGrid, Grid2D.Null) && Grid2D._0024ZEb(_1, _1.SkillTarget) && _1.CastSkillInfo._0024MOC(_1.ActionActor._0024KTb()).Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1)).m_selectable)
		{
			_1.StartCastSkill();
		}
	}
}
