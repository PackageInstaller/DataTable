using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpreadBufByOpponentAfterCastSkill : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSpreadBufByOpponentAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024hs(), _0024Hs(), _0024is());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024gs();
	}

	protected void _0024gs()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		m_owner._0024Cab();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Is());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024Is());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		BattleActorBase battleActorBase = _0024Gs();
		if (battleActorBase != null)
		{
			foreach (ActorBufBase item in battleActorBase._0024PgC().ToList())
			{
				BattleActorChar battleActorChar = ((_0024bl() != null) ? _0024bl() : m_owner);
				if (!item._0024Dl(categories) || !item.Config.CanSpread)
				{
					continue;
				}
				int num2 = item._0024Fl();
				if (_0024Js() == 1)
				{
					num2 = item.Config.LifeTime;
				}
				if (num2 != 0)
				{
					if (item._0024Ul(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier))
					{
						battleActorChar = item._0024bl();
					}
					ActorBufTriggerHelper._0024xu(_0024JkC(), item._0024wK(), item._0024xK(), num2, BufSrcType.BuffApply, battleActorChar, null, this);
					if (++num >= _0024js() && _0024js() > 0)
					{
						break;
					}
				}
			}
		}
		m_owner._0024Cab();
	}

	private BattleActorBase _0024Gs()
	{
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024ysC() != m_owner)
			{
				return m_owner;
			}
			List<BattleActorBase> list = activeSkill._0024XeA();
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return null;
	}

	private int _0024hs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Hs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024is()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Is()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024js()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024Js()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
