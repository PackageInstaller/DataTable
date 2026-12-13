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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024Hs(), _0024is(), _0024Is());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024Gs();
	}

	protected void _0024Gs()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		m_owner._0024bab();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024js());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024js());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		BattleActorBase battleActorBase = _0024hs();
		if (battleActorBase != null)
		{
			foreach (ActorBufBase item in battleActorBase._0024uBC().ToList())
			{
				BattleActorChar battleActorChar = ((_0024bl() != null) ? _0024bl() : m_owner);
				if (!item._0024Dl(categories) || !item.Config.CanSpread)
				{
					continue;
				}
				int num2 = item._0024Fl();
				if (_0024ks() == 1)
				{
					num2 = item.Config.LifeTime;
				}
				if (num2 != 0)
				{
					if (item._0024Ul(FightLogicFlag.FightLogicFlag_CountlessTiesCarrier))
					{
						battleActorChar = item._0024bl();
					}
					ActorBufTriggerHelper._0024Xu(_0024nFC(), item._0024wK(), item._0024xK(), num2, BufSrcType.BuffApply, battleActorChar, null, this);
					if (++num >= _0024Js() && _0024Js() > 0)
					{
						break;
					}
				}
			}
		}
		m_owner._0024bab();
	}

	private BattleActorBase _0024hs()
	{
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024boC() != m_owner)
			{
				return m_owner;
			}
			List<BattleActorBase> list = activeSkill._0024ZeA();
			if (list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return null;
	}

	private int _0024Hs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024is()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Is()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024js()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Js()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024ks()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
