using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCasterAndMeDistance : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024ng;

	private readonly int _0024Ng;

	private readonly int _0024og;

	public ActorBufActiveCondActiveSkillCasterAndMeDistance(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024ng = _1.CondParam1;
		_0024Ng = _1.CondParam2;
		_0024og = _1.CondParam3;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (!base._0024iFC(_1))
		{
			return false;
		}
		if (_0024tj() == null)
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		int num = 0;
		BattleActorChar obj = activeSkill._0024boC() as BattleActorChar;
		BattleGrid battleGrid = battleActorChar._0024WbC();
		BattleGrid battleGrid2 = obj._0024WbC();
		num = ((_0024og != 0) ? battleGrid._0024dH()._0024Bf(battleGrid2._0024dH()) : battleGrid._0024cf(battleGrid2));
		return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_0024ng, num, _0024Ng);
	}
}
