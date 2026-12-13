using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollector : IActorBufEffectTargetsCollector
{
	public enum SortProp
	{
		eSortProp_PhyDef = 1,
		eSortProp_MagDef,
		eSortProp_PhyAtt,
		eSortProp_MagAtt,
		eSortProp_CurHp,
		eSortProp_MaxHp,
		eSortProp_HpRate,
		eSortProp_CrRate,
		eSortProp_PhyAttOrMagAtt,
		eSortProp_Distance
	}

	protected readonly ActorBufBase m_buf;

	protected readonly int m_targetFilterId;

	protected readonly int m_targetCountMaxLimit;

	protected readonly List<BattleActorBase> m_srcTargets = new List<BattleActorBase>();

	protected List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected List<Grid2D> m_targetGrids = new List<Grid2D>();

	public ActorBufEffectTargetsCollector(ActorBufBase _1, int _1 = 0, int _1 = 0)
	{
		m_buf = _1;
		m_targetFilterId = _1;
		m_targetCountMaxLimit = _1;
	}

	public virtual void _0024RkC()
	{
		ActorSkillBase currentContextSkill = m_buf._0024al()._0024kgC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			if (currentContextSkill._0024ysC() == m_buf._0024al())
			{
				_0024zo(m_buf._0024al()._0024kgC().CurrentAffectTargets);
			}
			else
			{
				_0024Zo(currentContextSkill._0024ysC());
			}
		}
		else
		{
			_0024zo(m_buf._0024al()._0024kgC().CurrentAffectTargets);
		}
	}

	protected void _0024zo(List<BattleActorBase> _1)
	{
		if (_1 != null && !_0024bO(_1))
		{
			m_srcTargets.Clear();
			m_srcTargets.AddRange(_1);
		}
	}

	protected void _0024Zo(BattleActorBase _1)
	{
		m_srcTargets.Clear();
		m_srcTargets.Add(_1);
	}

	private void _0024aO()
	{
		if (m_srcTargets.Count != 0)
		{
			BattleActorCollector._0024ucb(m_buf._0024al(), m_buf._0024El(), m_srcTargets, m_targetFilterId, m_targetCountMaxLimit);
		}
	}

	public virtual void _0024UlC()
	{
		m_targets.Clear();
		_0024aO();
		foreach (BattleActorBase srcTarget in m_srcTargets)
		{
			_0024AO(srcTarget);
			if (m_targetCountMaxLimit > 0 && m_targets.Count >= m_targetCountMaxLimit)
			{
				break;
			}
		}
	}

	public List<BattleActorBase> _0024vlC()
	{
		return m_targets;
	}

	public virtual List<Grid2D> _0024ZkC()
	{
		m_targetGrids.Clear();
		foreach (BattleActorBase target in m_targets)
		{
			m_targetGrids.Add(target._0024lFC());
		}
		return m_targetGrids;
	}

	protected virtual bool _0024VlC(BattleActorBase _1)
	{
		if (_1._0024MFC())
		{
			if (m_targetFilterId != 0)
			{
				ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(m_targetFilterId);
				if (configDataActorBufTargetFilterInfo != null && configDataActorBufTargetFilterInfo.IgnoreDead)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	protected bool _0024AO(BattleActorBase _1)
	{
		if (m_targets.Contains(_1))
		{
			return true;
		}
		if (m_targetFilterId != 0 && !ActorBufTargetFilter._0024vT(m_buf._0024al(), _1, m_targetFilterId, m_buf))
		{
			return false;
		}
		if (!_0024VlC(_1))
		{
			return false;
		}
		m_targets.Add(_1);
		return true;
	}

	private bool _0024bO(List<BattleActorBase> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.Count != m_srcTargets.Count)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (m_srcTargets.get_Item(i) != _1.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}
}
