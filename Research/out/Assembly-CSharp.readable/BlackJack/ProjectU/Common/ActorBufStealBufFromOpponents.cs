using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealBufFromOpponents(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<BattleActorBase> _0024Hj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufExtraTargetsCollector;

	protected override void _0024flC()
	{
		base._0024flC();
		if (_0024qs())
		{
			m_bufExtraTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Qs(), _0024rs(), _0024Rs());
		}
	}

	protected override void _0024ilC()
	{
		base._0024ilC();
		if (m_bufExtraTargetsCollector != null)
		{
			m_bufExtraTargetsCollector._0024plC();
			m_bufExtraTargetsCollector._0024smC();
		}
	}

	protected override void _0024FlC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024VnC()).Categories;
		m_owner._0024hAb();
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (m_bufExtraTargetsCollector != null)
		{
			list = m_bufExtraTargetsCollector._0024SmC();
		}
		int num = ActorBufTriggerHelper._0024dU(m_owner, _0024vnC(), categories, _0024wnC(), list);
		if (num >= _0024wnC() && _0024WnC() > 0)
		{
			m_owner._0024AHC(_0024WnC(), _0024xnC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
		}
		if (list != null && list.Count > 0 && num >= _0024XnC() && _0024ynC() > 0)
		{
			foreach (BattleActorBase item in list)
			{
				item._0024AHC(_0024WnC(), _0024xnC(), -1, BufSrcType.BuffApply, (BattleActorChar)item, null, null, null);
			}
		}
		m_owner._0024hAb();
	}

	public virtual IEnumerable<BattleActorBase> _0024vnC()
	{
		_0024Hj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024WtC() == m_owner)
			{
				_0024Hj.AddRange(activeSkill._0024cEA());
			}
			else
			{
				_0024Hj.Add(activeSkill._0024WtC());
			}
		}
		return _0024Hj;
	}

	public virtual int _0024VnC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024wnC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public virtual int _0024WnC()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	public virtual int _0024xnC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected bool _0024qs()
	{
		return m_confInfo.FuncParams.Count > 4;
	}

	protected int _0024Qs()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024rs()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024Rs()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}

	public virtual int _0024XnC()
	{
		if (m_confInfo.FuncParams.Count <= 7)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(7);
	}

	public virtual int _0024ynC()
	{
		if (m_confInfo.FuncParams.Count <= 8)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(8);
	}
}
