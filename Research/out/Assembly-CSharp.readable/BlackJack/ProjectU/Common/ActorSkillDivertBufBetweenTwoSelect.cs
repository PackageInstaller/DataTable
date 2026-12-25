using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDivertBufBetweenTwoSelect : ActorSkillNonNormalAttackBase
{
	private BattleActorChar _0024WO;

	private BattleActorChar _0024xO;

	public ActorSkillDivertBufBetweenTwoSelect(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (p1 != null && base._0024fTC(p1))
		{
			return _0024AFA(p1._0024JH(), p2: true);
		}
		return false;
	}

	protected override bool _0024OuC(BattleGrid p1)
	{
		if (p1 != null && base._0024OuC(p1))
		{
			return _0024AFA(p1._0024JH(), p2: true);
		}
		return false;
	}

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		if (m_conf.FuncParams.get_Item(1) != 1)
		{
			return m_owner._0024oGC();
		}
		return p1;
	}

	protected override bool _0024jTC(BattleGrid p1)
	{
		if (m_skillPipeSelectGrid != null && p1 != null)
		{
			return _0024hTC(p1);
		}
		return false;
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		BattleActorChar p2 = ((m_skillPipeSelectGrid == null) ? null : m_skillPipeSelectGrid._0024JH());
		if (!_0024GTC(p1, p2, m_skillPipeSelectGrid))
		{
			return false;
		}
		ListUsePool<BattleGrid> listUsePool = _0024mEA(_0024FTC(m_skillPipeSelectGrid), _0024jEA(), null);
		bool result = listUsePool.Contains(p1);
		listUsePool._0024if();
		return result;
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		BattleActorChar battleActorChar = p1?._0024JH();
		if (!_0024AFA(p2 as BattleActorChar, p2: true) || battleActorChar == null || battleActorChar == p2 || battleActorChar._0024iGC() || battleActorChar._0024kkC() || !BattleTeamTypeRelationship._0024bYA(p2, battleActorChar) || _0024AFA(battleActorChar, p2: false) || !base._0024GTC(p1, p2, p3))
		{
			return false;
		}
		if (!battleActorChar._0024SHC(m_owner) && m_owner._0024THC(battleActorChar))
		{
			if (!BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar))
			{
				return m_owner._0024tHC(battleActorChar);
			}
			return true;
		}
		return false;
	}

	private bool _0024AFA(BattleActorChar p1, bool p2)
	{
		if (p1 == null || p1._0024iGC() || p1._0024kkC() || p1._0024oGC() == null)
		{
			return false;
		}
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(m_conf.FuncParams.get_Item(0));
		if (configDataBufCategorySetInfo == null)
		{
			return false;
		}
		foreach (ActorBufBase item in p1._0024LhC())
		{
			if ((!p2 || item.Config.CanSteal) && item._0024Dl(configDataBufCategorySetInfo.Categories))
			{
				return true;
			}
		}
		return false;
	}

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		if (p1 != null)
		{
			list.Add(new BattleGridInfo4Attack
			{
				m_battleGrid = p1,
				m_attackable = true
			});
		}
		if (p4 != null && p4 != p1)
		{
			list.Add(new BattleGridInfo4Attack
			{
				m_battleGrid = p4,
				m_attackable = true
			});
		}
		return list;
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorChar battleActorChar = p2?._0024JH();
		BattleActorChar battleActorChar2 = p3?._0024JH();
		if (battleActorChar != null)
		{
			list.Add(battleActorChar);
		}
		if (battleActorChar2 != null && battleActorChar2 != battleActorChar)
		{
			list.Add(battleActorChar2);
		}
		return list;
	}

	protected override void _0024tTC()
	{
		_0024WO = ((m_skillPipeSelectGrid == null) ? null : m_skillPipeSelectGrid._0024JH());
		_0024xO = ((m_skillPipeSelectGrid2 == null) ? null : m_skillPipeSelectGrid2._0024JH());
		m_skillPipeTargetList.Clear();
		m_skillPipeGridList.Clear();
		if (_0024WO != null)
		{
			m_skillPipeTargetList.Add(_0024WO);
			m_skillPipeGridList.Add(m_skillPipeSelectGrid);
		}
		if (_0024xO != null && _0024xO != _0024WO)
		{
			m_skillPipeTargetList.Add(_0024xO);
			m_skillPipeGridList.Add(m_skillPipeSelectGrid2);
		}
		_0024MDA();
		_0024nDA();
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
		if (_0024WO != null && _0024xO != null && !_0024xO._0024iGC() && !_0024xO._0024kkC() && _0024xO._0024oGC() != null && _0024xO._0024oGC()._0024JH() == _0024xO && _0024GTC(_0024xO._0024oGC(), _0024WO, _0024WO._0024oGC()))
		{
			ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(m_conf.FuncParams.get_Item(0));
			_0024xO._0024cIe(_0024WO, configDataBufCategorySetInfo.Categories, m_conf.FuncParams.get_Item(2), p4: true);
		}
		m_owner._0024hAb();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024WO = null;
		_0024xO = null;
	}
}
