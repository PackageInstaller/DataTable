using System;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondBase : IComparable<ActorBufActiveCondBase>
{
	protected readonly ConfigDataActorBufActiveCondInfo m_conf;

	protected bool Inverse => m_conf.ConditionInverse;

	protected ActorBufActiveCondBase(ConfigDataActorBufActiveCondInfo _1)
	{
		m_conf = _1;
	}

	public int CompareTo(ActorBufActiveCondBase _1)
	{
		return _0024Vj() - _1._0024Vj();
	}

	public abstract bool _0024EkC(ActorBufBase _1);

	public virtual void _0024FkC(ActorBufBase _1)
	{
	}

	public bool _0024vj(ActorBufBase _1)
	{
		if (!_0024EkC(_1))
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

	protected BattleActorBase _0024Wj(ActorBufBase _1)
	{
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return null;
		}
		if (_1._0024al() != actorSkillBase._0024ysC())
		{
			return actorSkillBase._0024ysC();
		}
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return null;
		}
		return actorSkillBase._0024XeA().First();
	}
}
