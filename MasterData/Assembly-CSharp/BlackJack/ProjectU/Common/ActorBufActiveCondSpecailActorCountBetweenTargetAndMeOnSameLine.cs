using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSpecailActorCountBetweenTargetAndMeOnSameLine : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024jh;

	private readonly int _0024Jh;

	private readonly int _0024kh;

	public ActorBufActiveCondSpecailActorCountBetweenTargetAndMeOnSameLine(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024jh = _1.CondParam1;
		_0024Jh = _1.CondParam2;
		_0024kh = _1.CondParam3;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		bool flag = _1._0024al() == actorSkillBase._0024boC();
		if (actorSkillBase._0024ZeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024ZeA().First() : actorSkillBase._0024boC());
		BattleActorChar battleActorChar = battleActorBase as BattleActorChar;
		if (!_1._0024al()._0024fj(battleActorChar, out var _2, out var _3))
		{
			return false;
		}
		List<Grid2D> list = Grid2D._0024bfb(_2, _3);
		List<BattleActorBase> list2 = new List<BattleActorBase>
		{
			_1._0024al(),
			battleActorBase
		};
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCompOwner)_1._0024al())._0024tNC())._0024OyC();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		foreach (Grid2D item in list)
		{
			BattleGrid battleGrid = battleCompMap._0024fZc(item);
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar2 = battleGrid._0024jH();
				if (battleActorChar2 != null && !list2.Contains(battleActorChar2))
				{
					list3.Add(battleActorChar2);
				}
			}
		}
		int num = 0;
		foreach (BattleActorBase item2 in list3)
		{
			if (ActorBufTargetFilter._0024VT(_1._0024al(), item2, _0024jh, _1))
			{
				num++;
			}
		}
		return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_0024Jh, num, _0024kh);
	}
}
