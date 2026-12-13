using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealBufFromOpponents(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024hj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufExtraTargetsCollector;

	protected override void _0024HkC()
	{
		base._0024HkC();
		if (_0024ps())
		{
			m_bufExtraTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Ps(), _0024qs(), _0024Qs());
		}
	}

	protected override void _0024KkC()
	{
		base._0024KkC();
		if (m_bufExtraTargetsCollector != null)
		{
			m_bufExtraTargetsCollector._0024RkC();
			m_bufExtraTargetsCollector._0024UlC();
		}
	}

	protected override void _0024ikC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024ymC()).Categories;
		m_owner._0024Cab();
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (m_bufExtraTargetsCollector != null)
		{
			list = m_bufExtraTargetsCollector._0024vlC();
		}
		int num = ActorBufTriggerHelper._0024BU(m_owner, _0024XmC(), categories, _0024YmC(), list);
		if (num >= _0024YmC() && _0024zmC() > 0)
		{
			m_owner._0024EGC(_0024zmC(), _0024ZmC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
		}
		if (list != null && list.Count > 0 && num >= _0024aMC() && _0024AMC() > 0)
		{
			foreach (BattleActorBase item in list)
			{
				item._0024EGC(_0024zmC(), _0024ZmC(), -1, BufSrcType.BuffApply, (BattleActorChar)item, null, null, null);
			}
		}
		m_owner._0024Cab();
	}

	public virtual IEnumerable<BattleActorBase> _0024XmC()
	{
		_0024hj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024ysC() == m_owner)
			{
				_0024hj.AddRange(activeSkill._0024XeA());
			}
			else
			{
				_0024hj.Add(activeSkill._0024ysC());
			}
		}
		return _0024hj;
	}

	public virtual int _0024ymC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024YmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public virtual int _0024zmC()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	public virtual int _0024ZmC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected bool _0024ps()
	{
		return m_confInfo.FuncParams.Count > 4;
	}

	protected int _0024Ps()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024qs()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024Qs()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}

	public virtual int _0024aMC()
	{
		if (m_confInfo.FuncParams.Count <= 7)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(7);
	}

	public virtual int _0024AMC()
	{
		if (m_confInfo.FuncParams.Count <= 8)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(8);
	}
}
