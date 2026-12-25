using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitie(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorFacilitie> _0024Np = new List<BattleActorFacilitie>();

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	protected override void _0024tTC()
	{
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		return true;
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_summonDestGrid = null;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		return _0024MUC(p1);
	}

	protected virtual bool _0024MUC(BattleGrid p1, int p2 = 0)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024nUC(p2));
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> p3 = new List<BattleGrid>();
		IBattleCompMap p4 = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024OtC())._0024SDd();
		if (!BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, p1._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, p4, p3, BattleActorSourceType.Summon, m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		switch (SummonType)
		{
		case 0:
		case 2:
			return true;
		case 1:
		{
			for (int num = _0024Np.Count - 1; num >= 0; num--)
			{
				if (_0024Np.get_Item(num) == null || (_0024Np.get_Item(num)._0024iGC() && _0024Np.get_Item(num)._0024kkC()))
				{
					_0024Np.RemoveAt(num);
				}
			}
			if (_0024Np.Count > 0)
			{
				p1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024XgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024ZfC();
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024wdA()._0024Ngd();
	}

	protected override ActionProcessAttackBase _0024TuC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024Np.Count; i++)
			{
				if (_0024Np.get_Item(i) != null && (!_0024Np.get_Item(i)._0024iGC() || !_0024Np.get_Item(i)._0024kkC()))
				{
					_0024Np.get_Item(i)._0024KkC();
					_0024Np.get_Item(i)._0024uAb(_0024Np.get_Item(i), p3: true);
				}
			}
			_0024Np.Clear();
		}
		return base._0024TuC();
	}

	protected BattleActorBase _0024XgA(BattleGrid p1, int p2 = 0)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool p3 = _0024NUC();
		Dictionary<PropertiesId, Fix64> p4 = null;
		PropertyUtil._0024Rf(out p4, m_charOwner, _0024oUC());
		if (m_env._0024ERC()._0024ggd(_0024nUC(p2), 0, 10000, (int)m_charOwner._0024BGC(), m_charOwner._0024bGC(), p1._0024DH().m_x, p1._0024DH().m_y, 0, out var p5, out var _, battleActorChar, p3, p4))
		{
			(p5 as BattleActorFacilitie)._0024TBA(battleActorChar);
			_0024Np.Add(p5 as BattleActorFacilitie);
			return p5;
		}
		return null;
	}

	protected virtual int _0024nUC(int p1)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual bool _0024NUC()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3) > 0;
		}
		return true;
	}

	protected virtual int _0024oUC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4);
		}
		return 0;
	}
}
