using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsBufAndSrcIsMe : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024FG;

	private readonly int _0024gG;

	public ActorBufActiveCondContainsBufAndSrcIsMe(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024FG = p1.CondParam1;
		_0024gG = p1.CondParam2;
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
		if (_0024FG == 1 && p1._0024al() == actorSkillBase._0024WtC())
		{
			foreach (BattleActorBase item in actorSkillBase._0024cEA())
			{
				bool flag = false;
				foreach (ActorBufBase item2 in item._0024LhC())
				{
					if (item2._0024wK() == _0024gG && p1._0024al() == item2._0024bl())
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
