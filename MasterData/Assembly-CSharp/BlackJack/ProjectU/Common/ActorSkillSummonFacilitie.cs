using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorFacilitie> _0024Dp = new List<BattleActorFacilitie>();

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	protected override void _0024tSC()
	{
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		return true;
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_summonDestGrid = null;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		return _0024mTC(_1);
	}

	protected virtual bool _0024mTC(BattleGrid _1, int _1 = 0)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024MTC(_1));
		if (configDataFacilitieInfo == null || configDataFacilitieInfo.States.Count == 0)
		{
			return false;
		}
		ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(configDataFacilitieInfo.States.get_Item(0));
		if (configDataFacilitieStateInfo == null)
		{
			return false;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024qsC())._0024QCd();
		if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, _1._0024DH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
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
			for (int num = _0024Dp.Count - 1; num >= 0; num--)
			{
				if (_0024Dp.get_Item(num) == null || (_0024Dp.get_Item(num)._0024MFC() && _0024Dp.get_Item(num)._0024ojC()))
				{
					_0024Dp.RemoveAt(num);
				}
			}
			if (_0024Dp.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024jgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024eEC();
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024rdA()._0024Lfd();
	}

	protected override ActionProcessAttackBase _0024TtC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024Dp.Count; i++)
			{
				if (_0024Dp.get_Item(i) != null && (!_0024Dp.get_Item(i)._0024MFC() || !_0024Dp.get_Item(i)._0024ojC()))
				{
					_0024Dp.get_Item(i)._0024OjC();
					_0024Dp.get_Item(i)._0024Pab(_0024Dp.get_Item(i), true);
				}
			}
			_0024Dp.Clear();
		}
		return base._0024TtC();
	}

	protected BattleActorBase _0024jgA(BattleGrid _1, int _1 = 0)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool flag = _0024nTC();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024Rf(out _2, m_charOwner, _0024NTC());
		if (m_env._0024gQC()._0024efd(_0024MTC(_1), 0, 10000, (int)m_charOwner._0024gFC(), m_charOwner._0024FFC(), _1._0024DH().m_x, _1._0024DH().m_y, 0, out var _3, out var _, battleActorChar, flag, _2))
		{
			(_3 as BattleActorFacilitie)._0024OBA(battleActorChar);
			_0024Dp.Add(_3 as BattleActorFacilitie);
			return _3;
		}
		return null;
	}

	protected virtual int _0024MTC(int _1)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual bool _0024nTC()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3) > 0;
		}
		return true;
	}

	protected virtual int _0024NTC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4);
		}
		return 0;
	}
}
