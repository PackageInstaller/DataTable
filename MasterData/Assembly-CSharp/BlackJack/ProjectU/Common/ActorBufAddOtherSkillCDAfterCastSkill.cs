using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddOtherSkillCDAfterCastSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufAddOtherSkillCDAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024PJ(), _0024qJ(), _0024QJ());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		int num = _0024sJ();
		if (num == 0 || !this._0024fU())
		{
			return;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		List<ActorSkillBase> list2 = new List<ActorSkillBase>();
		int num2 = _0024RJ();
		foreach (BattleActorBase item in _0024nFC())
		{
			foreach (ActorSkillBase item2 in item._0024JCC())
			{
				if (item2._0024AoC() != item._0024NCC() && item2._0024SCA((SkillGroup)_0024rJ()))
				{
					if (_0024OJ(num2, item2))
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
		List<ActorSkillBase> ;
		if (num > 0 && list.Count > num)
		{
			ShuffleTools._0024wf(_0024El(), list, out );
		}
		else
		{
			 = list;
		}
		List<ActorSkillBase> _2;
		if (num > 0 && list2.Count > num)
		{
			ShuffleTools._0024wf(_0024El(), list2, out _2);
		}
		else
		{
			_2 = list2;
		}
		int num3 = 0;
		int num4 = _0024OFC();
		int num5 = _0024SJ();
		ActorSkillBase actorSkillBase = _0024tJ();
		if (!actorSkillBase._0024EoC())
		{
			num5 = 0;
		}
		int num6 = actorSkillBase._0024zGA();
		foreach (ActorSkillBase item3 in )
		{
			if (num > 0 && num3 >= num)
			{
				break;
			}
			if (num5 != 2)
			{
				item3._0024CoC(num4);
				num3++;
			}
		}
		num3 = 0;
		foreach (ActorSkillBase item4 in _2)
		{
			if (num > 0 && num3 >= num)
			{
				break;
			}
			if (num5 == 1 || num5 == 2)
			{
				item4._0024boC()._0024DdC(item4._0024foC(), num6);
				num3++;
			}
		}
	}

	protected bool _0024OJ(int _1, ActorSkillBase _1)
	{
		switch (_1)
		{
		case 0:
			if (_1._0024BoC() <= 0)
			{
				return false;
			}
			break;
		case 2:
			if (_1._0024BoC() > 0)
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

	protected bool _0024pJ(ActorSkillBase _1)
	{
		if (_1._0024EoC())
		{
			return _1._0024boC()._0024CdC(_1._0024foC()) > 0;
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
		return _0024El()._0024SYC().ActionInitiatorActiveSkill;
	}

	public int _0024OFC()
	{
		ActorSkillBase actorSkillBase = _0024tJ();
		if (actorSkillBase == null)
		{
			return 0;
		}
		return -actorSkillBase._0024BoC();
	}
}
