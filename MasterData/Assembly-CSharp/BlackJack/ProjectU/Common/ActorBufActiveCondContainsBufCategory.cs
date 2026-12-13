using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsBufCategory : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024GG;

	private readonly int _0024hG;

	private readonly int _0024HG;

	private readonly bool _0024iG;

	private readonly bool _0024IG;

	public ActorBufActiveCondContainsBufCategory(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024GG = _1.CondParam1;
		_0024hG = _1.CondParam2;
		_0024HG = _1.CondParam3;
		_0024iG = _1.CondParam4 == 1;
		_0024IG = _1.CondParam5 > 0;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (_0024GG == 0)
		{
			return battleActorChar._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (_0024GG == 2)
		{
			foreach (BattleActorChar item in _1._0024El()._0024NqC())
			{
				if (item._0024EbC() == battleActorChar.MasterID)
				{
					return item._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
				}
			}
			return false;
		}
		if (_0024GG == 3)
		{
			if (_1._0024bl() == null)
			{
				return false;
			}
			return _1._0024bl()._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_0024GG == 1)
		{
			if (battleActorChar == actorSkillBase._0024boC())
			{
				foreach (BattleActorBase item2 in actorSkillBase._0024ZeA())
				{
					if (item2._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG))
					{
						return true;
					}
				}
			}
			else if (actorSkillBase._0024ZeA().Contains(_1._0024al()))
			{
				return actorSkillBase._0024boC()._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
			}
		}
		if (_0024GG == 4)
		{
			return actorSkillBase._0024boC()._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (_0024GG == 5 && actorSkillBase._0024aEA() != null && actorSkillBase._0024aEA()._0024jH() != null)
		{
			return actorSkillBase._0024aEA()._0024jH()._0024HcC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		return false;
	}
}
