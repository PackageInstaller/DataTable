using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealBufFromOpponents(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024hj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufExtraTargetsCollector;

	protected override void _0024lFC()
	{
		base._0024lFC();
		if (_0024Ps())
		{
			m_bufExtraTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024qs(), _0024Qs(), _0024rs());
		}
	}

	protected override void _0024oFC()
	{
		base._0024oFC();
		if (m_bufExtraTargetsCollector != null)
		{
			m_bufExtraTargetsCollector._0024vFC();
			m_bufExtraTargetsCollector._0024yGC();
		}
	}

	protected override void _0024LFC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024BiC()).Categories;
		m_owner._0024bab();
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (m_bufExtraTargetsCollector != null)
		{
			list = m_bufExtraTargetsCollector._0024YGC();
		}
		int num = ActorBufTriggerHelper._0024cU(m_owner, _0024biC(), categories, _0024ciC(), list);
		if (num >= _0024ciC() && _0024CiC() > 0)
		{
			m_owner._0024jcC(_0024CiC(), _0024diC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
		}
		if (list != null && list.Count > 0 && num >= _0024DiC() && _0024eiC() > 0)
		{
			foreach (BattleActorBase item in list)
			{
				item._0024jcC(_0024CiC(), _0024diC(), -1, BufSrcType.BuffApply, (BattleActorChar)item, null, null, null);
			}
		}
		m_owner._0024bab();
	}

	public virtual IEnumerable<BattleActorBase> _0024biC()
	{
		_0024hj.Clear();
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill != null)
		{
			if (activeSkill._0024boC() == m_owner)
			{
				_0024hj.AddRange(activeSkill._0024ZeA());
			}
			else
			{
				_0024hj.Add(activeSkill._0024boC());
			}
		}
		return _0024hj;
	}

	public virtual int _0024BiC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024ciC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public virtual int _0024CiC()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	public virtual int _0024diC()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected bool _0024Ps()
	{
		return m_confInfo.FuncParams.Count > 4;
	}

	protected int _0024qs()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Qs()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024rs()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}

	public virtual int _0024DiC()
	{
		if (m_confInfo.FuncParams.Count <= 7)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(7);
	}

	public virtual int _0024eiC()
	{
		if (m_confInfo.FuncParams.Count <= 8)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(8);
	}
}
