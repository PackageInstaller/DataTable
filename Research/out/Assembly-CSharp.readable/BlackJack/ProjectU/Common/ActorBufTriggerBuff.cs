using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerBuff : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufTriggerBuff(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
		if (_0024qu() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else if (_0024qu() == 1)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024Qu(), _0024ru());
		}
		else if (_0024qu() == 2 && m_srcActorChar != null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
		}
	}

	private int _0024qu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Qu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ru()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Ru()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024su()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual bool _0024pNC()
	{
		return false;
	}

	protected virtual bool _0024PNC()
	{
		return true;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected virtual bool _0024qNC(ActorBufBase p1)
	{
		return p1._0024wK() == _0024Ru();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		bool flag = _0024PNC();
		if (flag)
		{
			m_owner._0024Abb(p2: true);
		}
		bool flag2 = _0024pNC();
		foreach (BattleActorBase item in _0024hlC())
		{
			List<ActorBufBase> list = item._0024LhC();
			List<ActorBufBase> list2 = new List<ActorBufBase>();
			foreach (ActorBufBase item2 in list)
			{
				if (_0024qNC(item2))
				{
					list2.Add(item2);
				}
			}
			foreach (ActorBufBase item3 in list2)
			{
				int p = item3._0024wK();
				int p2 = item3._0024xK();
				int p3 = item3._0024Fl();
				BattleActorChar p4 = item3._0024bl();
				ActorSkillBase p5 = item3._0024Bl();
				ActorPassiveSkill p6 = item3._0024cl();
				ActorBufBase p7 = item3._0024Cl();
				if (!(item3 is ActorBufTriggerable actorBufTriggerable))
				{
					continue;
				}
				if (flag2)
				{
					actorBufTriggerable._0024LU(p1: true);
				}
				actorBufTriggerable._0024QlC();
				if (_0024su() == 1)
				{
					item._0024bHC(item3);
				}
				else if (_0024su() == 0)
				{
					item._0024bHC(item3);
					item._0024AHC(p, p2, p3, BufSrcType.BuffApply, p4, p5, p6, p7);
				}
				else if (_0024su() == 2)
				{
					if (item3._0024zK() != null)
					{
						if (item3._0024zK().Config.ReplaceRule == ReplaceRule.ReplaceRule_Accumulate || item3._0024zK().Config.ReplaceRule == ReplaceRule.ReplaceRule_AccumulateBySource)
						{
							item._0024cHC(item3._0024zK(), 1);
						}
					}
					else if (item3.Config.ReplaceRule == ReplaceRule.ReplaceRule_Accumulate || item3.Config.ReplaceRule == ReplaceRule.ReplaceRule_AccumulateBySource)
					{
						item._0024cHC(item3, 1);
					}
				}
				else
				{
					_0024su();
					_ = 3;
				}
				if (flag2)
				{
					actorBufTriggerable._0024LU(p1: false);
				}
			}
		}
		if (flag)
		{
			m_owner._0024Abb(p2: false);
		}
	}
}
