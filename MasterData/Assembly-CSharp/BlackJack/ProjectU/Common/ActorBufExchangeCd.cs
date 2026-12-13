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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024HO(), _0024iO(), _0024IO());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (m_srcSkill != null)
		{
			return _0024nFC().Count > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override void _0024LFC()
	{
		int num = 0;
		bool flag = _0024JO();
		foreach (BattleActorBase item in _0024nFC())
		{
			ActorSkillBase actorSkillBase = _0024hO(item);
			if (actorSkillBase == null)
			{
				continue;
			}
			if (num == 0)
			{
				num = actorSkillBase._0024BoC();
			}
			else if (flag)
			{
				if (actorSkillBase._0024BoC() > num)
				{
					num = actorSkillBase._0024BoC();
				}
			}
			else if (actorSkillBase._0024BoC() < num)
			{
				num = actorSkillBase._0024BoC();
			}
			actorSkillBase._0024fCA(0, _1: true);
		}
		if (num > 0)
		{
			m_srcSkill._0024coC(num);
		}
	}

	protected ActorSkillBase _0024hO(BattleActorBase _1)
	{
		ActorSkillBase actorSkillBase = null;
		bool flag = _0024jO();
		foreach (ActorSkillBase item in _1._0024JCC())
		{
			if (!item._0024BCA())
			{
				continue;
			}
			if (actorSkillBase == null)
			{
				actorSkillBase = item;
			}
			else if (flag)
			{
				if (item._0024BoC() > actorSkillBase._0024BoC())
				{
					actorSkillBase = item;
				}
			}
			else if (item._0024BoC() < actorSkillBase._0024BoC())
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
