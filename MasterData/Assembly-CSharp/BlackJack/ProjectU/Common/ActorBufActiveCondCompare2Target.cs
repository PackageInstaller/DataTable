using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondCompare2Target : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024Yg;

	private readonly int _0024zg;

	private readonly int _0024Zg;

	private readonly int _0024aG;

	public ActorBufActiveCondCompare2Target(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Yg = p1.CondParam1;
		_0024zg = p1.CondParam2;
		_0024Zg = p1.CondParam3;
		_0024aG = p1.CondParam4;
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
		BattleActorBase p2 = (flag ? actorSkillBase._0024qeA() : actorSkillBase._0024WtC());
		return _0024xj(_0024Yg, _0024zg, _0024Zg, p1._0024al(), p2);
	}

	private bool _0024xj(int p1, int p2, int p3, BattleActorBase p4, BattleActorBase p5)
	{
		int num = 0;
		List<int> list = null;
		if (_0024aG > 0)
		{
			list = new List<int>();
			list.Add(_0024aG);
		}
		num = PropertyCompare._0024Kf(p1, p4, list);
		int p6 = (int)((long)PropertyCompare._0024Kf(p1, p5, list) * (long)p3 / 10000);
		return PropertyCompare._0024mf(p2, num, p6);
	}
}
