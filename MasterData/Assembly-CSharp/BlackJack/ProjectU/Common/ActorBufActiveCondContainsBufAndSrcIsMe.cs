using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsBufAndSrcIsMe : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024FG;

	private readonly int _0024gG;

	public ActorBufActiveCondContainsBufAndSrcIsMe(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024FG = _1.CondParam1;
		_0024gG = _1.CondParam2;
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
		if (_0024FG == 1 && _1._0024al() == actorSkillBase._0024ysC())
		{
			foreach (BattleActorBase item in actorSkillBase._0024XeA())
			{
				bool flag = false;
				foreach (ActorBufBase item2 in item._0024PgC())
				{
					if (item2._0024wK() == _0024gG && _1._0024al() == item2._0024bl())
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}
}
