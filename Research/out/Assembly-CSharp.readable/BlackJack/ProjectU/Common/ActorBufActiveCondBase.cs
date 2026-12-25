using System;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondBase : IComparable<ActorBufActiveCondBase>
{
	protected readonly ConfigDataActorBufActiveCondInfo m_conf;

	protected bool Inverse => m_conf.ConditionInverse;

	protected ActorBufActiveCondBase(ConfigDataActorBufActiveCondInfo p1)
	{
		m_conf = p1;
	}

	public int CompareTo(ActorBufActiveCondBase p1)
	{
		return _0024Vj() - p1._0024Vj();
	}

	public abstract bool _0024clC(ActorBufBase p1);

	public virtual void _0024dlC(ActorBufBase p1)
	{
	}

	public bool _0024vj(ActorBufBase p1)
	{
		if (!_0024clC(p1))
		{
			return Inverse;
		}
		return !Inverse;
	}

	public ActorBufActiveCondType _0024Vj()
	{
		return m_conf.ActiveCondType;
	}

	public int _0024wj()
	{
		return m_conf.ID;
	}

	protected BattleActorBase _0024Wj(ActorBufBase p1)
	{
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return null;
		}
		if (p1._0024al() != actorSkillBase._0024WtC())
		{
			return actorSkillBase._0024WtC();
		}
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return null;
		}
		return actorSkillBase._0024cEA().First();
	}
}
