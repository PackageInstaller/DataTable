using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected BattleGrid m_summonDestGrid;

	private List<BattleActorFacilitie> _0024jp = new List<BattleActorFacilitie>();

	protected virtual int SummonType => m_conf.FuncParams.get_Item(1);

	protected override void _0024WoC()
	{
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		return true;
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_summonDestGrid = null;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		return _0024PpC(_1);
	}

	protected virtual bool _0024PpC(BattleGrid _1, int _1 = 0)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(_0024qpC(_1));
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
		IBattleCompMap battleCompMap = ((IBattleCompOwner)((IBattleActorCharCompOwner)m_owner)._0024tNC())._0024OyC();
		if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, _1._0024dH(), configDataFacilitieInfo, configDataFacilitieStateInfo, battleCompMap, list, BattleActorSourceType.Summon, m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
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
			for (int num = _0024jp.Count - 1; num >= 0; num--)
			{
				if (_0024jp.get_Item(num) == null || (_0024jp.get_Item(num)._0024QbC() && _0024jp.get_Item(num)._0024sEC()))
				{
					_0024jp.RemoveAt(num);
				}
			}
			if (_0024jp.Count > 0)
			{
				_1 = 1033;
				return false;
			}
			break;
		}
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024mgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024IaC();
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		_0024TdA()._0024JAd();
	}

	protected override ActionProcessAttackBase _0024xOC()
	{
		if (SummonType == 2)
		{
			for (int i = 0; i < _0024jp.Count; i++)
			{
				if (_0024jp.get_Item(i) != null && (!_0024jp.get_Item(i)._0024QbC() || !_0024jp.get_Item(i)._0024sEC()))
				{
					_0024jp.get_Item(i)._0024SEC();
					_0024jp.get_Item(i)._0024oab(_0024jp.get_Item(i), true);
				}
			}
			_0024jp.Clear();
		}
		return base._0024xOC();
	}

	protected BattleActorBase _0024mgA(BattleGrid _1, int _1 = 0)
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		bool flag = _0024QpC();
		Dictionary<PropertiesId, Fix64> _2 = null;
		PropertyUtil._0024rf(out _2, m_charOwner, _0024rpC());
		if (m_env._0024JmC()._0024cAd(_0024qpC(_1), 0, 10000, (int)m_charOwner._0024kbC(), m_charOwner._0024JbC(), _1._0024dH().m_x, _1._0024dH().m_y, 0, out var _3, out var _, battleActorChar, flag, _2))
		{
			(_3 as BattleActorFacilitie)._0024rBA(battleActorChar);
			_0024jp.Add(_3 as BattleActorFacilitie);
			return _3;
		}
		return null;
	}

	protected virtual int _0024qpC(int _1)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected virtual bool _0024QpC()
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3) > 0;
		}
		return true;
	}

	protected virtual int _0024rpC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4);
		}
		return 0;
	}
}
