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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024WmC(), _0024xmC());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024tmC().Count >= 1;
	}

	protected override void _0024ikC()
	{
		if (_0024UmC() > 0 || _0024VmC() > 0)
		{
			RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024TmC()).Categories;
			m_owner._0024Cab();
			foreach (BattleActorBase item in _0024tmC())
			{
				int num = m_owner._0024rGC(item, categories, _0024umC());
				if (num >= _0024umC() && _0024UmC() > 0)
				{
					m_owner._0024EGC(_0024UmC(), _0024vmC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
				if (num >= _0024umC() && _0024VmC() > 0)
				{
					item._0024EGC(_0024VmC(), _0024wmC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024Cab();
		}
		else
		{
			RepeatedField<BufCategory> categories2 = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024TmC()).Categories;
			m_owner._0024Cab();
			ActorBufTriggerHelper._0024BU(m_owner, _0024tmC(), categories2, _0024umC());
			m_owner._0024Cab();
		}
	}

	public virtual List<BattleActorBase> _0024tmC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	public virtual int _0024TmC()
	{
		return 0;
	}

	public virtual int _0024umC()
	{
		return 1;
	}

	public virtual int _0024UmC()
	{
		return 0;
	}

	public virtual int _0024vmC()
	{
		return 0;
	}

	public virtual int _0024VmC()
	{
		return 0;
	}

	public virtual int _0024wmC()
	{
		return 0;
	}

	public virtual int _0024WmC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024xmC()
	{
		return -1;
	}
}
