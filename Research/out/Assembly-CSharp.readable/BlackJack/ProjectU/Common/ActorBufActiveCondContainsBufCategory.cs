using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsBufCategory : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024GG;

	private readonly int _0024hG;

	private readonly int _0024HG;

	private readonly bool _0024iG;

	private readonly bool _0024IG;

	public ActorBufActiveCondContainsBufCategory(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024GG = p1.CondParam1;
		_0024hG = p1.CondParam2;
		_0024HG = p1.CondParam3;
		_0024iG = p1.CondParam4 == 1;
		_0024IG = p1.CondParam5 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (_0024GG == 0)
		{
			return battleActorChar._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (_0024GG == 2)
		{
			foreach (BattleActorChar item in p1._0024El()._0024QVC())
			{
				if (item._0024wgC() == battleActorChar.MasterID)
				{
					return item._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
				}
			}
			return false;
		}
		if (_0024GG == 3)
		{
			if (p1._0024bl() == null)
			{
				return false;
			}
			return p1._0024bl()._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_0024GG == 1)
		{
			if (battleActorChar == actorSkillBase._0024WtC())
			{
				foreach (BattleActorBase item2 in actorSkillBase._0024cEA())
				{
					if (item2._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG))
					{
						return true;
					}
				}
			}
			else if (actorSkillBase._0024cEA().Contains(p1._0024al()))
			{
				return actorSkillBase._0024WtC()._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
			}
		}
		if (_0024GG == 4)
		{
			return actorSkillBase._0024WtC()._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		if (_0024GG == 5 && actorSkillBase._0024CEA() != null && actorSkillBase._0024CEA()._0024JH() != null)
		{
			return actorSkillBase._0024CEA()._0024JH()._0024zhC(_0024hG, _0024HG, _0024iG, _0024IG);
		}
		return false;
	}
}
