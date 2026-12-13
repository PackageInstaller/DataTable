using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectTeleportGrid : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (!(_1.CastSkillInfo is ActorSkillTeleport actorSkillTeleport))
		{
			return;
		}
		bool flag = false;
		foreach (BattleGridInfo4Select item in actorSkillTeleport._0024RgA(_1.SkillTarget))
		{
			if (item.m_selectable && Grid2D._0024ZEb(item.m_battleGrid._0024dH(), _1))
			{
				flag = true;
				_1.SetUIState2TeleportConfirm(_1);
				break;
			}
		}
		if (!flag && (_1.ActionActor.IsNeedExtraAction || _1.ActionActor.IsNeedExtraMove))
		{
			_1.SetUIState2Default();
		}
	}
}
