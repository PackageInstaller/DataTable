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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024ls(), _0024Ls(), _0024ms());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024Ks();
	}

	protected void _0024Ks()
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
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Ms());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _0024Ms());
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		int num = 0;
		foreach (ActorBufBase item in m_owner._0024uBC().ToList())
		{
			if (!item._0024kl() && item._0024Dl(categories) && item.Config.CanSpread)
			{
				BattleActorChar battleActorChar = ((item._0024bl() != null) ? item._0024bl() : m_owner);
				ActorBufTriggerHelper._0024Xu(_0024nFC(), item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.BuffApply, battleActorChar, null, this);
				if (++num >= _0024ns() && _0024ns() > 0)
				{
					break;
				}
			}
		}
		m_owner._0024bab();
	}

	private int _0024ls()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Ls()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ms()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Ms()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024ns()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
