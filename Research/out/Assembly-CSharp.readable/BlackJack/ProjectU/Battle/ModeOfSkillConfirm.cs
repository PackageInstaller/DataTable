using System.Linq;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSkillConfirm : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (Grid2D._0024HFb(p1.TargetGrid, Grid2D.Null) && Grid2D._0024hFb(p2, p1.TargetGrid))
		{
			if (!(p1.CastSkillInfo is ActorSkillTeleport actorSkillTeleport))
			{
				return;
			}
			if (actorSkillTeleport._0024dGA(p1.SkillTarget).ToList().Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2))
				.m_selectable)
			{
				p1.StartCastSkill();
			}
		}
		if (Grid2D._0024hFb(p1.TargetGrid, Grid2D.Null) && Grid2D._0024hFb(p2, p1.SkillTarget) && p1.CastSkillInfo._0024juC(p1.ActionActor._0024Wub()).Find((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2)).m_selectable)
		{
			p1.StartCastSkill();
		}
	}
}
