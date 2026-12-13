using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetAndMeOnSameLine : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024Rh;

	private readonly bool _0024sh;

	private readonly bool _0024Sh;

	public ActorBufActiveCondTargetAndMeOnSameLine(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Rh = _1.CondParam1 > 0;
		_0024sh = _1.CondParam2 > 0;
		_0024Sh = _1.CondParam3 > 0;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = null;
		bool flag = false;
		Grid2D _2;
		Grid2D _3;
		if (_0024Sh)
		{
			_2 = actorSkillBase._0024yeA()._0024DH();
			battleActorChar = actorSkillBase._0024yeA()._0024JH();
			flag = _1._0024al()._0024Fj(_2, out _3);
		}
		else
		{
			bool flag2 = _1._0024al() == actorSkillBase._0024ysC();
			if (actorSkillBase._0024XeA().Count == 0)
			{
				return false;
			}
			battleActorChar = (flag2 ? actorSkillBase._0024XeA().First() : actorSkillBase._0024ysC()) as BattleActorChar;
			flag = _1._0024al()._0024fj(battleActorChar, out _3, out _2);
		}
		if (flag)
		{
			if (_0024Rh)
			{
				List<BattleActorBase> list = new List<BattleActorBase>();
				list.Add(_1._0024al());
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
				List<Grid2D> list2 = Grid2D._0024Cfb(_3, _2);
				IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)_1._0024al())._0024qsC();
				foreach (Grid2D item in list2)
				{
					BattleGrid battleGrid = battleActorEnv._0024tEd(item);
					if (battleGrid != null)
					{
						BattleActorChar battleActorChar2 = battleGrid._0024JH();
						if (battleActorChar2 != null && !list.Contains(battleActorChar2) && (!_0024sh || !BattleTeamTypeRelationship._0024hyA(_1._0024al(), battleActorChar2)))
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
