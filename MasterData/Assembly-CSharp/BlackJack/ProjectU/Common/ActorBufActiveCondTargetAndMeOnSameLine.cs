using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetAndMeOnSameLine : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024Rh;

	private readonly bool _0024sh;

	private readonly bool _0024Sh;

	public ActorBufActiveCondTargetAndMeOnSameLine(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Rh = p1.CondParam1 > 0;
		_0024sh = p1.CondParam2 > 0;
		_0024Sh = p1.CondParam3 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = null;
		bool flag = false;
		Grid2D p2;
		Grid2D p3;
		if (_0024Sh)
		{
			p2 = actorSkillBase._0024CEA()._0024DH();
			battleActorChar = actorSkillBase._0024CEA()._0024JH();
			flag = p1._0024al()._0024Fj(p2, out p3);
		}
		else
		{
			bool flag2 = p1._0024al() == actorSkillBase._0024WtC();
			if (actorSkillBase._0024cEA().Count == 0)
			{
				return false;
			}
			battleActorChar = (flag2 ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC()) as BattleActorChar;
			flag = p1._0024al()._0024fj(battleActorChar, out p3, out p2);
		}
		if (flag)
		{
			if (_0024Rh)
			{
				List<BattleActorBase> list = new List<BattleActorBase>();
				list.Add(p1._0024al());
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
				List<Grid2D> list2 = Grid2D._0024IFb(p3, p2);
				IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)p1._0024al())._0024OtC();
				foreach (Grid2D item in list2)
				{
					BattleGrid battleGrid = battleActorEnv._0024vFd(item);
					if (battleGrid != null)
					{
						BattleActorChar battleActorChar2 = battleGrid._0024JH();
						if (battleActorChar2 != null && !list.Contains(battleActorChar2) && (!_0024sh || !BattleTeamTypeRelationship._0024bYA(p1._0024al(), battleActorChar2)))
						{
							return false;
						}
					}
				}
			}
			return true;
		}
		return false;
	}
}
