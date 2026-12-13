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

	public ActorBufActiveCondCompare2Target(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Yg = _1.CondParam1;
		_0024zg = _1.CondParam2;
		_0024Zg = _1.CondParam3;
		_0024aG = _1.CondParam4;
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
		bool flag = _1._0024al() == actorSkillBase._0024ysC();
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024LeA() : actorSkillBase._0024ysC());
		return _0024xj(_0024Yg, _0024zg, _0024Zg, _1._0024al(), battleActorBase);
	}

	private bool _0024xj(int _1, int _1, int _1, BattleActorBase _1, BattleActorBase _1)
	{
		int num = 0;
		List<int> list = null;
		if (_0024aG > 0)
		{
			list = new List<int>();
			list.Add(_0024aG);
		}
		num = PropertyCompare._0024Kf(_1, _1, list);
		int num2 = (int)((long)PropertyCompare._0024Kf(_1, _1, list) * (long)_1 / 10000);
		return PropertyCompare._0024mf(_1, num, num2);
	}
}
