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

	public ActorBufActiveCondSpecailActorCountBetweenTargetAndMeOnSameLine(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024jh = p1.CondParam1;
		_0024Jh = p1.CondParam2;
		_0024kh = p1.CondParam3;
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
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC());
		BattleActorChar p2 = battleActorBase as BattleActorChar;
		if (!p1._0024al()._0024fj(p2, out var p3, out var p4))
		{
			return false;
		}
		List<Grid2D> list = Grid2D._0024IFb(p3, p4);
		List<BattleActorBase> list2 = new List<BattleActorBase>
		{
			p1._0024al(),
			battleActorBase
		};
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCompOwner)p1._0024al())._0024OtC())._0024SDd();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		foreach (Grid2D item in list)
		{
			BattleGrid battleGrid = battleCompMap._0024wEC(item);
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null && !list2.Contains(battleActorChar))
				{
					list3.Add(battleActorChar);
				}
			}
		}
		int num = 0;
		foreach (BattleActorBase item2 in list3)
		{
			if (ActorBufTargetFilter._0024vx(p1._0024al(), item2, _0024jh, p1))
			{
				num++;
			}
		}
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)_0024Jh, num, _0024kh);
	}
}
