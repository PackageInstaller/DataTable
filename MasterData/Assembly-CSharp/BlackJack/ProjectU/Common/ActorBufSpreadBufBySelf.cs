using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpreadBufBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSpreadBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Ks(), _0024ls(), _0024Ls());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024ks();
	}

	protected void _0024ks()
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
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024ms());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024ms());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		foreach (ActorBufBase item in m_owner._0024PgC().ToList())
		{
			if (!item._0024kl() && item._0024Dl(categories) && item.Config.CanSpread)
			{
				BattleActorChar battleActorChar = ((item._0024bl() != null) ? item._0024bl() : m_owner);
				ActorBufTriggerHelper._0024xu(_0024JkC(), item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.BuffApply, battleActorChar, null, this);
				if (++num >= _0024Ms() && _0024Ms() > 0)
				{
					break;
				}
			}
		}
		m_owner._0024Cab();
	}

	private int _0024Ks()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024ls()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Ls()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ms()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Ms()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
