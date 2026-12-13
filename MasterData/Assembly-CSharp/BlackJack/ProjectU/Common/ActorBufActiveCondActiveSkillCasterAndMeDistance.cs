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

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (!base._0024EkC(_1))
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
		BattleActorChar obj = activeSkill._0024ysC() as BattleActorChar;
		BattleGrid battleGrid = battleActorChar._0024SFC();
		BattleGrid battleGrid2 = obj._0024SFC();
		num = ((_0024og != 0) ? battleGrid._0024DH()._0024cf(battleGrid2._0024DH()) : battleGrid._0024Cf(battleGrid2));
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)_0024ng, num, _0024Ng);
	}
}
