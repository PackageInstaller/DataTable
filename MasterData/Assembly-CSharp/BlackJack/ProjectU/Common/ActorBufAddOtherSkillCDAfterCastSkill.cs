using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddOtherSkillCDAfterCastSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufAddOtherSkillCDAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024PJ(), _0024qJ(), _0024QJ());
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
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
		int num = _0024sJ();
		if (num == 0 || !this._0024gU())
		{
			return;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		List<ActorSkillBase> list2 = new List<ActorSkillBase>();
		int p = _0024RJ();
		foreach (BattleActorBase item in _0024hlC())
		{
			foreach (ActorSkillBase item2 in item._0024biC())
			{
				if (item2._0024wtC() != item._0024fiC() && item2._0024vCA((SkillGroup)_0024rJ()))
				{
					if (_0024OJ(p, item2))
					{
						list.Add(item2);
					}
					if (_0024pJ(item2))
					{
						list2.Add(item2);
					}
				}
			}
		}
		List<ActorSkillBase> p2;
		if (num > 0 && list.Count > num)
		{
			ShuffleTools._0024Wf(_0024El(), list, out p2);
		}
		else
		{
			p2 = list;
		}
		List<ActorSkillBase> p3;
		if (num > 0 && list2.Count > num)
		{
			ShuffleTools._0024Wf(_0024El(), list2, out p3);
		}
		else
		{
			p3 = list2;
		}
		int num2 = 0;
		int p4 = _0024IlC();
		int num3 = _0024SJ();
		ActorSkillBase actorSkillBase = _0024tJ();
		if (!actorSkillBase._0024aTC())
		{
			num3 = 0;
		}
		int p5 = actorSkillBase._0024KhA();
		foreach (ActorSkillBase item3 in p2)
		{
			if (num > 0 && num2 >= num)
			{
				break;
			}
			if (num3 != 2)
			{
				item3._0024ytC(p4);
				num2++;
			}
		}
		num2 = 0;
		foreach (ActorSkillBase item4 in p3)
		{
			if (num > 0 && num2 >= num)
			{
				break;
			}
			if (num3 == 1 || num3 == 2)
			{
				item4._0024WtC()._0024viC(item4._0024ATC(), p5);
				num2++;
			}
		}
	}

	protected bool _0024OJ(int p1, ActorSkillBase p2)
	{
		switch (p1)
		{
		case 0:
			if (p2._0024xtC() <= 0)
			{
				return false;
			}
			break;
		case 2:
			if (p2._0024xtC() > 0)
			{
				return false;
			}
			break;
		default:
			_ = 1;
			break;
		}
		return true;
	}

	protected bool _0024pJ(ActorSkillBase p1)
	{
		if (p1._0024aTC())
		{
			return p1._0024WtC()._0024uiC(p1._0024ATC()) > 0;
		}
		return false;
	}

	protected int _0024PJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024qJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024QJ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024rJ()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024RJ()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024sJ()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024SJ()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected ActorSkillBase _0024tJ()
	{
		return _0024El()._0024Wed().ActionInitiatorActiveSkill;
	}

	public int _0024IlC()
	{
		ActorSkillBase actorSkillBase = _0024tJ();
		if (actorSkillBase == null)
		{
			return 0;
		}
		return -actorSkillBase._0024xtC();
	}
}
