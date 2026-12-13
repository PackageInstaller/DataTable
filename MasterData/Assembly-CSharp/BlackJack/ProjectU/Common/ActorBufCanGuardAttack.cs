using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufCanGuardAttack(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), IActorBufWithSrcAndTargets
{
	private Grid2D? _0024NH;

	protected int m_hitCount;

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public List<BattleActorBase> ListActorPosChangeAfterGuardAttack = new List<BattleActorBase>();

	protected List<BattleActorBase> m_targetEnemies = new List<BattleActorBase>();

	protected SkillFormType? m_initSkillFormType;

	protected override void _0024HkC()
	{
		if (m_srcSkill != null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
			if (m_srcSkill._0024yeA() != null)
			{
				_0024NH = Grid2D._0024Efb(m_srcSkill._0024yeA()._0024DH(), m_owner._0024lFC());
			}
			m_hitCount = 0;
			m_initSkillFormType = m_srcSkill._0024FEA(null);
		}
	}

	protected int _0024KL()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024lL()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024LL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024mL()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected bool _0024ML()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4) > 0;
		}
		return false;
	}

	protected bool _0024nL()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	protected int _0024NL()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}

	protected int _0024oL()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 0;
	}

	protected int _0024OL()
	{
		return 1;
	}

	protected int _0024pL()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	protected int _0024PL()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	public virtual List<BattleGrid> _0024RKC()
	{
		int num = _0024pL();
		if (num > 0)
		{
			return _0024qL(num);
		}
		if (!_0024NH.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		Grid2D grid2D = Grid2D._0024efb(m_owner._0024lFC(), _0024NH.Value);
		foreach (BattleGridInfo4Attack item in m_srcSkill._0024HSC(_0024El()._0024tEd(grid2D), _0024ML(), _1: false, null, m_initSkillFormType))
		{
			list.Add(item.m_battleGrid);
		}
		return list;
	}

	private List<BattleGrid> _0024qL(int _1)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024PL());
		if (configDataBufRangeToForm == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024El()._0024QUC())
		{
			if (ActorBufTargetFilter._0024vT(m_owner, item, _1, this))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (BattleActorChar item2 in list)
		{
			list2.Add(item2._0024lFC());
		}
		List<BattleGrid> list3 = new List<BattleGrid>();
		foreach (BattleActorChar item3 in list)
		{
			BattleGrid battleGrid = item3._0024SFC();
			if (battleGrid == null)
			{
				continue;
			}
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024by(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
			foreach (BattleGrid item4 in listUsePool)
			{
				if (item4 != null && !list2.Contains(item4._0024DH()) && !list3.Contains(item4))
				{
					list3.Add(item4);
				}
			}
			listUsePool._0024if();
		}
		return list3;
	}

	protected override void _0024KkC()
	{
		ListActorPosChangeAfterGuardAttack.Clear();
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected void _0024QL(List<BattleGrid> _1, ref BattleGrid _1)
	{
		m_targetEnemies.Clear();
		m_targetEnemies.AddRange(_0024JkC());
		if (!_0024nL())
		{
			return;
		}
		int num = int.MaxValue;
		if (!_0024NH.HasValue || m_targetEnemies.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = m_targetEnemies.get_Item(0);
		foreach (BattleGrid item in _1)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D grid2D = Grid2D._0024Efb(battleActorBase._0024lFC(), item._0024DH());
			if ((_0024NH.Value.X == 0 && grid2D.X == 0) || (_0024NH.Value.Y == 0 && grid2D.Y == 0))
			{
				int num2 = Grid2D._0024afb(m_owner._0024lFC(), item._0024DH());
				if (num2 < num)
				{
					num = num2;
					_1 = item;
				}
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar) && !m_targetEnemies.Contains(battleActorChar))
				{
					m_targetEnemies.Add(battleActorChar);
				}
			}
		}
	}

	protected override void _0024ikC()
	{
		if (_0024mL() > 0 && _0024SKC() >= _0024mL())
		{
			return;
		}
		BattleActorBase battleActorBase = _0024JkC().FirstOrDefault();
		if (battleActorBase == null || battleActorBase._0024MFC() || BattleTeamTypeRelationship._0024HyA(battleActorBase._0024gFC(), m_owner._0024gFC()) || m_owner._0024MFC())
		{
			return;
		}
		BattleGrid battleGrid = battleActorBase._0024SFC();
		List<BattleGrid> list = _0024RKC();
		if (!list.Contains(battleGrid))
		{
			if (!battleGrid._0024NH())
			{
				return;
			}
			bool flag = false;
			foreach (BattleGrid item in battleGrid._0024LH())
			{
				if (list.Contains(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		BattleGrid  = null;
		_0024QL(list, ref );
		if ( != null)
		{
			m_owner._0024jab(m_owner, ._0024DH());
		}
		int num = _0024NL();
		if (num > 0)
		{
			battleActorBase._0024kAb(battleActorBase, num, 0, , _0024NH);
		}
		int num2 = _0024oL();
		if (num2 > 0)
		{
			m_owner._0024Lab(m_owner, num2);
			m_owner._0024Cab();
			BattleActorChar battleActorChar = ((_0024bl() != null) ? _0024bl() : m_owner);
			ActorBufTriggerHelper._0024xu(m_targetEnemies, _0024KL(), _0024lL(), -1, BufSrcType.BuffApply, battleActorChar, null, this);
			m_owner._0024Cab();
			m_owner._0024Cab();
			ActorBufTriggerHelper._0024Xu(m_owner, _0024LL(), _0024OL(), -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024Cab();
		}
		else
		{
			m_owner._0024Cab();
			ActorBufTriggerHelper._0024Xu(m_owner, _0024LL(), _0024OL(), -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024Cab();
			m_owner._0024Cab();
			BattleActorChar battleActorChar2 = ((_0024bl() != null) ? _0024bl() : m_owner);
			ActorBufTriggerHelper._0024xu(m_targetEnemies, _0024KL(), _0024lL(), -1, BufSrcType.BuffApply, battleActorChar2, null, this);
			m_owner._0024Cab();
		}
		_0024sL();
		battleActorBase._0024Cab();
		if (battleActorBase._0024Ki())
		{
			battleActorBase._0024oi(_1: true);
		}
		if (battleActorBase._0024MFC())
		{
			int num3 = ((m_srcSkill != null) ? m_srcSkill._0024XsC() : 0);
			DamageSourceInfo damageSourceInfo = new DamageSourceInfo(DamageSourceType.Skill, num3);
			battleActorBase._0024pi(m_owner, damageSourceInfo);
		}
		battleActorBase._0024Cab();
		m_owner._0024MiC(m_owner);
		m_hitCount++;
	}

	public virtual void _0024sKC()
	{
		if (_0024SKC() >= _0024mL())
		{
			m_owner.BattleActorBufContainer._0024FGC(_0024wK());
		}
	}

	public Grid2D? _0024rL()
	{
		return _0024NH;
	}

	protected virtual int _0024SKC()
	{
		return m_hitCount;
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		_0024NH = null;
		m_hitCount = 0;
		ListActorPosChangeAfterGuardAttack.Clear();
	}

	public void _0024RL(BattleActorBase _1)
	{
		if (!ListActorPosChangeAfterGuardAttack.Contains(_1))
		{
			ListActorPosChangeAfterGuardAttack.Add(_1);
		}
	}

	public void _0024sL()
	{
		for (int i = 0; i < ListActorPosChangeAfterGuardAttack.Count; i++)
		{
			BattleActorBase battleActorBase = ListActorPosChangeAfterGuardAttack.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024qsC()._0024tEd(battleActorBase._0024lFC())?._0024IH(battleActorBase, _1: false);
		}
		ListActorPosChangeAfterGuardAttack.Clear();
	}

	public BattleActorBase _0024tKC()
	{
		if (_0024nL())
		{
			return m_owner;
		}
		return null;
	}

	public List<BattleActorBase> _0024TKC()
	{
		if (_0024nL())
		{
			return m_targetEnemies;
		}
		return EnumerableEmptyRefs.EmptyActorList;
	}
}
