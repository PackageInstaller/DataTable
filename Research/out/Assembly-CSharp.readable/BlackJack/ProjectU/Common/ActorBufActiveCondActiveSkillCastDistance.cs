using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCastDistance : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024mg;

	private readonly int _0024Mg;

	public ActorBufActiveCondActiveSkillCastDistance(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024mg = p1.CondParam1;
		_0024Mg = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		p1._0024al();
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
		BattleActorChar battleActorChar = null;
		if (activeSkill._0024cEA().Count > 0)
		{
			battleActorChar = activeSkill._0024qeA();
		}
		if (battleActorChar == null)
		{
			return false;
		}
		int num = 0;
		BattleActorChar battleActorChar2 = null;
		BattleActorChar battleActorChar3 = null;
		if (p1._0024El()._0024Lgd() != battleActorChar)
		{
			battleActorChar2 = battleActorChar;
		}
		else
		{
			BattleActorChar battleActorChar4 = activeSkill._0024qDA();
			if (battleActorChar4 != null)
			{
				battleActorChar2 = battleActorChar4;
			}
		}
		if (battleActorChar2 == null)
		{
			return false;
		}
		if (!(activeSkill._0024WtC() is BattleActorChar battleActorChar5))
		{
			return false;
		}
		BattleGrid battleGrid = battleActorChar2._0024oGC();
		BattleGrid battleGrid2 = activeSkill._0024KTC();
		if (battleGrid2 == null)
		{
			battleGrid2 = battleActorChar5._0024oGC();
		}
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		num = _0024ClC(battleGrid2, battleGrid);
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)_0024mg, num, _0024Mg);
	}

	public virtual int _0024ClC(BattleGrid p1, BattleGrid p2)
	{
		return p2._0024Cf(p1);
	}
}
