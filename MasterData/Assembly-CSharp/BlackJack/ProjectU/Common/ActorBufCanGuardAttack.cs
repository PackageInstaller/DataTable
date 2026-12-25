using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufCanGuardAttack(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4), IActorBufWithSrcAndTargets
{
	private Grid2D? _0024oH;

	protected int m_hitCount;

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public List<BattleActorBase> ListActorPosChangeAfterGuardAttack = new List<BattleActorBase>();

	protected List<BattleActorBase> m_targetEnemies = new List<BattleActorBase>();

	protected SkillFormType? m_initSkillFormType;

	protected override void _0024flC()
	{
		if (m_srcSkill != null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
			if (m_srcSkill._0024CEA() != null)
			{
				_0024oH = Grid2D._0024KFb(m_srcSkill._0024CEA()._0024DH(), m_owner._0024GGC());
			}
			m_hitCount = 0;
			m_initSkillFormType = m_srcSkill._0024kEA(null);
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

	public virtual List<BattleGrid> _0024pLC()
	{
		int num = _0024pL();
		if (num > 0)
		{
			return _0024qL(num);
		}
		if (!_0024oH.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		Grid2D p = Grid2D._0024kFb(m_owner._0024GGC(), _0024oH.Value);
		foreach (BattleGridInfo4Attack item in m_srcSkill._0024gTC(_0024El()._0024vFd(p), _0024ML(), p3: false, null, m_initSkillFormType))
		{
			list.Add(item.m_battleGrid);
		}
		return list;
	}

	private List<BattleGrid> _0024qL(int p1)
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024PL());
		if (configDataBufRangeToForm == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024El()._0024rVC())
		{
			if (ActorBufTargetFilter._0024vx(m_owner, item, p1, this))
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
			list2.Add(item2._0024GGC());
		}
		List<BattleGrid> list3 = new List<BattleGrid>();
		foreach (BattleActorChar item3 in list)
		{
			BattleGrid battleGrid = item3._0024oGC();
			if (battleGrid == null)
			{
				continue;
			}
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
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

	protected override void _0024ilC()
	{
		ListActorPosChangeAfterGuardAttack.Clear();
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024QL(List<BattleGrid> p1, ref BattleGrid p2)
	{
		m_targetEnemies.Clear();
		m_targetEnemies.AddRange(_0024hlC());
		if (!_0024nL())
		{
			return;
		}
		int num = int.MaxValue;
		if (!_0024oH.HasValue || m_targetEnemies.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = m_targetEnemies.get_Item(0);
		foreach (BattleGrid item in p1)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D grid2D = Grid2D._0024KFb(battleActorBase._0024GGC(), item._0024DH());
			if ((_0024oH.Value.X == 0 && grid2D.X == 0) || (_0024oH.Value.Y == 0 && grid2D.Y == 0))
			{
				int num2 = Grid2D._0024gFb(m_owner._0024GGC(), item._0024DH());
				if (num2 < num)
				{
					num = num2;
					p2 = item;
				}
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar) && !m_targetEnemies.Contains(battleActorChar))
				{
					m_targetEnemies.Add(battleActorChar);
				}
			}
		}
	}

	protected override void _0024FlC()
	{
		if (_0024mL() > 0 && _0024qLC() >= _0024mL())
		{
			return;
		}
		BattleActorBase battleActorBase = _0024hlC().FirstOrDefault();
		if (battleActorBase == null || battleActorBase._0024iGC() || BattleTeamTypeRelationship._0024BYA(battleActorBase._0024BGC(), m_owner._0024BGC()) || m_owner._0024iGC())
		{
			return;
		}
		BattleGrid battleGrid = battleActorBase._0024oGC();
		List<BattleGrid> list = _0024pLC();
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
		BattleGrid p = null;
		_0024QL(list, ref p);
		if (p != null)
		{
			m_owner._0024NAb(m_owner, p._0024DH());
		}
		int num = _0024NL();
		if (num > 0)
		{
			battleActorBase._0024pbb(battleActorBase, num, 0, p, _0024oH);
		}
		int num2 = _0024oL();
		if (num2 > 0)
		{
			m_owner._0024qAb(m_owner, num2);
			m_owner._0024hAb();
			BattleActorChar p2 = ((_0024bl() != null) ? _0024bl() : m_owner);
			ActorBufTriggerHelper._0024Yu(m_targetEnemies, _0024KL(), _0024lL(), -1, BufSrcType.BuffApply, p2, null, this);
			m_owner._0024hAb();
			m_owner._0024hAb();
			ActorBufTriggerHelper._0024zu(m_owner, _0024LL(), _0024OL(), -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024hAb();
		}
		else
		{
			m_owner._0024hAb();
			ActorBufTriggerHelper._0024zu(m_owner, _0024LL(), _0024OL(), -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024hAb();
			m_owner._0024hAb();
			BattleActorChar p3 = ((_0024bl() != null) ? _0024bl() : m_owner);
			ActorBufTriggerHelper._0024Yu(m_targetEnemies, _0024KL(), _0024lL(), -1, BufSrcType.BuffApply, p3, null, this);
			m_owner._0024hAb();
		}
		_0024sL();
		battleActorBase._0024hAb();
		if (battleActorBase._0024Ki())
		{
			battleActorBase._0024oi(p1: true);
		}
		if (battleActorBase._0024iGC())
		{
			int p4 = ((m_srcSkill != null) ? m_srcSkill._0024wtC() : 0);
			DamageSourceInfo p5 = new DamageSourceInfo(DamageSourceType.Skill, p4);
			battleActorBase._0024pi(m_owner, p5);
		}
		battleActorBase._0024hAb();
		m_owner._0024IjC(m_owner);
		m_hitCount++;
	}

	public virtual void _0024PLC()
	{
		if (_0024qLC() >= _0024mL())
		{
			m_owner.BattleActorBufContainer._0024BHC(_0024wK());
		}
	}

	public Grid2D? _0024rL()
	{
		return _0024oH;
	}

	protected virtual int _0024qLC()
	{
		return m_hitCount;
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		_0024oH = null;
		m_hitCount = 0;
		ListActorPosChangeAfterGuardAttack.Clear();
	}

	public void _0024RL(BattleActorBase p1)
	{
		if (!ListActorPosChangeAfterGuardAttack.Contains(p1))
		{
			ListActorPosChangeAfterGuardAttack.Add(p1);
		}
	}

	public void _0024sL()
	{
		for (int i = 0; i < ListActorPosChangeAfterGuardAttack.Count; i++)
		{
			BattleActorBase battleActorBase = ListActorPosChangeAfterGuardAttack.get_Item(i);
			((IBattleActorCharCompOwner)battleActorBase)._0024OtC()._0024vFd(battleActorBase._0024GGC())?._0024IH(battleActorBase, p2: false);
		}
		ListActorPosChangeAfterGuardAttack.Clear();
	}

	public BattleActorBase _0024QLC()
	{
		if (_0024nL())
		{
			return m_owner;
		}
		return null;
	}

	public List<BattleActorBase> _0024rLC()
	{
		if (_0024nL())
		{
			return m_targetEnemies;
		}
		return EnumerableEmptyRefs.EmptyActorList;
	}
}
