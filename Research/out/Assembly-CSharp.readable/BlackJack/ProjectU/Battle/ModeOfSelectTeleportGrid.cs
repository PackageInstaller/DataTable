using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectTeleportGrid : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (!(p1.CastSkillInfo is ActorSkillTeleport actorSkillTeleport))
		{
			return;
		}
		bool flag = false;
		foreach (BattleGridInfo4Select item in actorSkillTeleport._0024dGA(p1.SkillTarget))
		{
			if (item.m_selectable && Grid2D._0024hFb(item.m_battleGrid._0024DH(), p2))
			{
				flag = true;
				p1.SetUIState2TeleportConfirm(p2);
				break;
			}
		}
		if (!flag && (p1.ActionActor.IsNeedExtraAction || p1.ActionActor.IsNeedExtraMove))
		{
			p1.SetUIState2Default();
		}
	}
}
