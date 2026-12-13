using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealBufFromMultipleTarget : ActorBufTriggerable
{
	private readonly List<BattleActorBase> _0024Gj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufStealBufFromMultipleTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024aiC(), _0024AiC());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024WHC().Count >= 1;
	}

	protected override void _0024LFC()
	{
		if (_0024yHC() > 0 || _0024zHC() > 0)
		{
			RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024xHC()).Categories;
			m_owner._0024bab();
			foreach (BattleActorBase item in _0024WHC())
			{
				int num = m_owner._0024VcC(item, categories, _0024XHC());
				if (num >= _0024XHC() && _0024yHC() > 0)
				{
					m_owner._0024jcC(_0024yHC(), _0024YHC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
				if (num >= _0024XHC() && _0024zHC() > 0)
				{
					item._0024jcC(_0024zHC(), _0024ZHC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024bab();
		}
		else
		{
			RepeatedField<BufCategory> categories2 = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024xHC()).Categories;
			m_owner._0024bab();
			ActorBufTriggerHelper._0024cU(m_owner, _0024WHC(), categories2, _0024XHC());
			m_owner._0024bab();
		}
	}

	public virtual List<BattleActorBase> _0024WHC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	public virtual int _0024xHC()
	{
		return 0;
	}

	public virtual int _0024XHC()
	{
		return 1;
	}

	public virtual int _0024yHC()
	{
		return 0;
	}

	public virtual int _0024YHC()
	{
		return 0;
	}

	public virtual int _0024zHC()
	{
		return 0;
	}

	public virtual int _0024ZHC()
	{
		return 0;
	}

	public virtual int _0024aiC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024AiC()
	{
		return -1;
	}
}
