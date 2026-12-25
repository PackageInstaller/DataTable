using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufSpreadBufBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSpreadBufBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Ls(), _0024ms(), _0024Ms());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024ls();
	}

	protected void _0024ls()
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
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024ns());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024ns());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		foreach (ActorBufBase item in m_owner._0024LhC().ToList())
		{
			if (!item._0024kl() && item._0024Dl(categories) && item.Config.CanSpread)
			{
				BattleActorChar p = ((item._0024bl() != null) ? item._0024bl() : m_owner);
				ActorBufTriggerHelper._0024Yu(_0024hlC(), item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.BuffApply, p, null, this);
				if (++num >= _0024Ns() && _0024Ns() > 0)
				{
					break;
				}
			}
		}
		m_owner._0024hAb();
	}

	private int _0024Ls()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024ms()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Ms()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ns()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Ns()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
