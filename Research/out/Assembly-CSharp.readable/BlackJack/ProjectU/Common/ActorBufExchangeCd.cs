using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExchangeCd : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExchangeCd(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024HO(), _0024iO(), _0024IO());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (m_srcSkill != null)
		{
			return _0024hlC().Count > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override void _0024FlC()
	{
		int num = 0;
		bool flag = _0024JO();
		foreach (BattleActorBase item in _0024hlC())
		{
			ActorSkillBase actorSkillBase = _0024hO(item);
			if (actorSkillBase == null)
			{
				continue;
			}
			if (num == 0)
			{
				num = actorSkillBase._0024xtC();
			}
			else if (flag)
			{
				if (actorSkillBase._0024xtC() > num)
				{
					num = actorSkillBase._0024xtC();
				}
			}
			else if (actorSkillBase._0024xtC() < num)
			{
				num = actorSkillBase._0024xtC();
			}
			actorSkillBase._0024HCA(0, p2: true);
		}
		if (num > 0)
		{
			m_srcSkill._0024XtC(num);
		}
	}

	protected ActorSkillBase _0024hO(BattleActorBase p1)
	{
		ActorSkillBase actorSkillBase = null;
		bool flag = _0024jO();
		foreach (ActorSkillBase item in p1._0024biC())
		{
			if (!item._0024eCA())
			{
				continue;
			}
			if (actorSkillBase == null)
			{
				actorSkillBase = item;
			}
			else if (flag)
			{
				if (item._0024xtC() > actorSkillBase._0024xtC())
				{
					actorSkillBase = item;
				}
			}
			else if (item._0024xtC() < actorSkillBase._0024xtC())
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
