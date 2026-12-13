using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCastDistance : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024mg;

	private readonly int _0024Mg;

	public ActorBufActiveCondActiveSkillCastDistance(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024mg = _1.CondParam1;
		_0024Mg = _1.CondParam2;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		_1._0024al();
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
		BattleActorChar battleActorChar = null;
		if (activeSkill._0024XeA().Count > 0)
		{
			battleActorChar = activeSkill._0024LeA();
		}
		if (battleActorChar == null)
		{
			return false;
		}
		int num = 0;
		BattleActorChar battleActorChar2 = null;
		BattleActorChar battleActorChar3 = null;
		if (_1._0024El()._0024Jfd() != battleActorChar)
		{
			battleActorChar2 = battleActorChar;
		}
		else
		{
			BattleActorChar battleActorChar4 = activeSkill._0024LDA();
			if (battleActorChar4 != null)
			{
				battleActorChar2 = battleActorChar4;
			}
		}
		if (battleActorChar2 == null)
		{
			return false;
		}
		if (!(activeSkill._0024ysC() is BattleActorChar battleActorChar5))
		{
			return false;
		}
		BattleGrid battleGrid = battleActorChar2._0024SFC();
		BattleGrid battleGrid2 = activeSkill._0024mSC();
		if (battleGrid2 == null)
		{
			battleGrid2 = battleActorChar5._0024SFC();
		}
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		num = _0024fkC(battleGrid2, battleGrid);
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)_0024mg, num, _0024Mg);
	}

	public virtual int _0024fkC(BattleGrid _1, BattleGrid _1)
	{
		return _1._0024Cf(_1);
	}
}
