using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerBuff : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufTriggerBuff(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
		if (_0024Ou() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else if (_0024Ou() == 1)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024pu(), _0024Pu());
		}
		else if (_0024Ou() == 2 && m_srcActorChar != null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
		}
	}

	private int _0024Ou()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024pu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Pu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024qu()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Qu()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual bool _0024QMC()
	{
		return false;
	}

	protected virtual bool _0024rMC()
	{
		return true;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected virtual bool _0024RMC(ActorBufBase _1)
	{
		return _1._0024wK() == _0024qu();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		bool flag = _0024rMC();
		if (flag)
		{
			m_owner._0024wab(_1: true);
		}
		bool flag2 = _0024QMC();
		foreach (BattleActorBase item in _0024JkC())
		{
			List<ActorBufBase> list = item._0024PgC();
			List<ActorBufBase> list2 = new List<ActorBufBase>();
			foreach (ActorBufBase item2 in list)
			{
				if (_0024RMC(item2))
				{
					list2.Add(item2);
				}
			}
			foreach (ActorBufBase item3 in list2)
			{
				int num = item3._0024wK();
				int num2 = item3._0024xK();
				int num3 = item3._0024Fl();
				BattleActorChar battleActorChar = item3._0024bl();
				ActorSkillBase actorSkillBase = item3._0024Bl();
				ActorPassiveSkill actorPassiveSkill = item3._0024cl();
				ActorBufBase actorBufBase = item3._0024Cl();
				if (!(item3 is ActorBufTriggerable actorBufTriggerable))
				{
					continue;
				}
				if (flag2)
				{
					actorBufTriggerable._0024kU(_1: true);
				}
				actorBufTriggerable._0024tkC();
				if (_0024Qu() == 1)
				{
					item._0024fGC(item3);
				}
				else if (_0024Qu() == 0)
				{
					item._0024fGC(item3);
					item._0024EGC(num, num2, num3, BufSrcType.BuffApply, battleActorChar, actorSkillBase, actorPassiveSkill, actorBufBase);
				}
				else if (_0024Qu() == 2)
				{
					if (item3._0024zK() != null)
					{
						if (item3._0024zK().Config.ReplaceRule == ReplaceRule.ReplaceRule_Accumulate || item3._0024zK().Config.ReplaceRule == ReplaceRule.ReplaceRule_AccumulateBySource)
						{
							item._0024gGC(item3._0024zK(), 1);
						}
					}
					else if (item3.Config.ReplaceRule == ReplaceRule.ReplaceRule_Accumulate || item3.Config.ReplaceRule == ReplaceRule.ReplaceRule_AccumulateBySource)
					{
						item._0024gGC(item3, 1);
					}
				}
				else
				{
					_0024Qu();
					_ = 3;
				}
				if (flag2)
				{
					actorBufTriggerable._0024kU(_1: false);
				}
			}
		}
		if (flag)
		{
			m_owner._0024wab(_1: false);
		}
	}
}
