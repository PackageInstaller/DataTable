using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCasterAndMeDistance : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024ng;

	private readonly int _0024Ng;

	private readonly int _0024og;

	public ActorBufActiveCondActiveSkillCasterAndMeDistance(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024ng = p1.CondParam1;
		_0024Ng = p1.CondParam2;
		_0024og = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (!base._0024clC(p1))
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
		BattleActorChar obj = activeSkill._0024WtC() as BattleActorChar;
		BattleGrid battleGrid = battleActorChar._0024oGC();
		BattleGrid battleGrid2 = obj._0024oGC();
		return PropertyCompare._0024Mf(p2: (_0024og != 0) ? battleGrid._0024DH()._0024cf(battleGrid2._0024DH()) : battleGrid._0024Cf(battleGrid2), p1: (PropertyCompare.CompareOperator)_0024ng, p3: _0024Ng);
	}
}
