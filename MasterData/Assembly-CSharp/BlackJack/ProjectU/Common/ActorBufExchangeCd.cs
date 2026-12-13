using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExchangeCd : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExchangeCd(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024HO(), _0024iO(), _0024IO());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (m_srcSkill != null)
		{
			return _0024JkC().Count > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024ikC()
	{
		int num = 0;
		bool flag = _0024JO();
		foreach (BattleActorBase item in _0024JkC())
		{
			ActorSkillBase actorSkillBase = _0024hO(item);
			if (actorSkillBase == null)
			{
				continue;
			}
			if (num == 0)
			{
				num = actorSkillBase._0024YsC();
			}
			else if (flag)
			{
				if (actorSkillBase._0024YsC() > num)
				{
					num = actorSkillBase._0024YsC();
				}
			}
			else if (actorSkillBase._0024YsC() < num)
			{
				num = actorSkillBase._0024YsC();
			}
			actorSkillBase._0024CCA(0, _1: true);
		}
		if (num > 0)
		{
			m_srcSkill._0024zsC(num);
		}
	}

	protected ActorSkillBase _0024hO(BattleActorBase _1)
	{
		ActorSkillBase actorSkillBase = null;
		bool flag = _0024jO();
		foreach (ActorSkillBase item in _1._0024fhC())
		{
			if (!item._0024zcA())
			{
				continue;
			}
			if (actorSkillBase == null)
			{
				actorSkillBase = item;
			}
			else if (flag)
			{
				if (item._0024YsC() > actorSkillBase._0024YsC())
				{
					actorSkillBase = item;
				}
			}
			else if (item._0024YsC() < actorSkillBase._0024YsC())
			{
				actorSkillBase = item;
			}
		}
		return actorSkillBase;
	}

	protected int _0024HO()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024iO()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024IO()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024jO()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected bool _0024JO()
	{
		return m_confInfo.FuncParams.get_Item(4) == 1;
	}
}
