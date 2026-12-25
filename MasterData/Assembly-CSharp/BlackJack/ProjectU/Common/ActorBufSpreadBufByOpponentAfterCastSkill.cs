using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpreadBufByOpponentAfterCastSkill : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSpreadBufByOpponentAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024is(), _0024Is(), _0024js());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024hs();
	}

	protected void _0024hs()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		m_owner._0024hAb();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Js());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024Js());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		BattleActorBase battleActorBase = _0024Hs();
		if (battleActorBase != null)
		{
			foreach (ActorBufBase item in battleActorBase._0024LhC().ToList())
			{
				BattleActorChar p = ((_0024bl() != null) ? _0024bl() : m_owner);
				if (!item._0024Dl(categories) || !item.Config.CanSpread)
				{
					continue;
				}
				int num2 = item._0024Fl();
				if (_0024Ks() == 1)
				{
					num2 = item.Config.LifeTime;
				}
				if (num2 != 0)
				{
					if (item._0024Ul(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier))
					{
						p = item._0024bl();
					}
					ActorBufTriggerHelper._0024Yu(_0024hlC(), item._0024wK(), item._0024xK(), num2, BufSrcType.BuffApply, p, null, this);
					if (++num >= _0024ks() && _0024ks() > 0)
					{
						break;
					}
				}
			}
		}
		m_owner._0024hAb();
	}

	private BattleActorBase _0024Hs()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024WtC() != m_owner)
			{
				return m_owner;
			}
			List<BattleActorBase> list = activeSkill._0024cEA();
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return null;
	}

	private int _0024is()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Is()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024js()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Js()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024ks()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024Ks()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
