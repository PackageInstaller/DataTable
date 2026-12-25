using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndSummonRush(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillTeleportAndCastDirSkill(p1, p2)
{
	private readonly List<BattleActorChar> _0024qp = new List<BattleActorChar>();

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon) || (m_conf.FuncParams.get_Item(2) == 1 && _0024qp.Exists((BattleActorChar battleActorChar) => !battleActorChar._0024iGC() && !battleActorChar._0024kkC())))
		{
			p1 = 1033;
			return false;
		}
		return m_env._0024ERC()._0024Tgd(m_owner._0024cGC(), 1, out p1);
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (p1 != null && p1._0024JH() == null)
		{
			return base._0024fTC(p1);
		}
		return false;
	}

	protected override bool _0024OuC(BattleGrid p1)
	{
		return _0024fTC(p1);
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		BattleGrid battleGrid = p3 ?? m_skillPipeSelectGrid;
		if (battleGrid == null || p1 == null || battleGrid == p1 || !Grid2D._0024iFb(battleGrid._0024DH(), p1._0024DH()) || !base._0024GTC(p1, p2, battleGrid))
		{
			return false;
		}
		Grid2D p4;
		return _0024HGA(battleGrid, p1, out p4) != null;
	}

	public override bool _0024quC(BattleGrid p1, Grid2D p2, Grid2D p3, out int p4)
	{
		if (!base._0024quC(p1, p2, p3, out p4))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024ERC();
		if (!_0024GTC(battleActorEnv._0024vFd(p3), m_owner, battleActorEnv._0024vFd(p2)))
		{
			p4 = 1032;
			return false;
		}
		return true;
	}

	private BattleGrid _0024HGA(BattleGrid p1, BattleGrid p2, out Grid2D p3, bool p4 = false)
	{
		Grid2D grid2D = p1._0024DH();
		Grid2D p5 = Grid2D._0024KFb(p2._0024DH(), grid2D);
		p3 = grid2D;
		int num = 0;
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p1, _0024kEA(p1), _0024KuC(p1, p2));
		foreach (BattleGrid item in listUsePool)
		{
			Grid2D grid2D2 = item._0024DH();
			if (Grid2D._0024iFb(grid2D, grid2D2) && Grid2D._0024jFb(grid2D, Grid2D._0024kFb(grid2D, p5), grid2D, grid2D2))
			{
				int num2 = Grid2D._0024gFb(grid2D, grid2D2);
				if (num2 > num)
				{
					num = num2;
					p3 = grid2D2;
				}
			}
		}
		listUsePool._0024if();
		if (num == 0)
		{
			return null;
		}
		ConfigDataCharacterInfo characterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_conf.FuncParams.get_Item(0));
		BattleGrid destGrid = null;
		GridUtility._0024ef(m_env._0024ERC()._0024ked(), p3, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid == p1 || !battleGrid._0024gH(characterInfo.MoveType) || (battleGrid._0024JH() != null && (p4 || battleGrid._0024JH() != m_owner)))
			{
				return false;
			}
			if (characterInfo.IsGiantism)
			{
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						BattleGrid battleGrid2 = m_env._0024ERC()._0024vFd(Grid2D._0024kFb(battleGrid._0024DH(), new Grid2D(i, j)));
						if (battleGrid2 == null || battleGrid2._0024cH() == GridType.GridType_Invalid)
						{
							return false;
						}
					}
				}
			}
			destGrid = battleGrid;
			return true;
		});
		return destGrid;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		IBattleActorEnv battleActorEnv = m_env._0024ERC();
		if (!_0024fTC(p1) || m_skillPipeSelectGrid2 == null || m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon) || m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		m_owner._0024MAb(m_owner);
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024fAb(m_owner, p1._0024DH(), p4: true, actionProcessAttackBase?.m_id ?? 0, 0);
		battleActorEnv._0024hfd(m_charOwner, p1._0024DH());
		_0024neA(m_owner);
		m_charOwner._0024EjC(m_charOwner);
		m_charOwner._0024fjC(m_owner._0024wgC());
		_0024HDA();
		m_owner._0024nAb(m_owner);
		m_owner._0024hAb();
		if (m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			return;
		}
		if (m_conf.FuncParams.get_Item(2) == 2)
		{
			foreach (BattleActorChar item in _0024qp)
			{
				if (!item._0024iGC() && !item._0024kkC())
				{
					item._0024KkC();
					item._0024uAb(item, p3: true);
				}
			}
			_0024qp.Clear();
			m_owner._0024hAb();
		}
		BattleGrid battleGrid = _0024HGA(p1, m_skillPipeSelectGrid2, out var _, p4: true);
		if (battleGrid == null)
		{
			battleActorEnv._0024Ngd();
			return;
		}
		PropertyUtil._0024Rf(out var p5, m_charOwner, m_conf.FuncParams.get_Item(5));
		int p6 = ((m_conf.FuncParams.get_Item(1) == 0) ? m_charOwner._0024WgC() : m_conf.FuncParams.get_Item(1));
		int p7 = ((m_conf.FuncParams.get_Item(4) == 0) ? m_owner.GetHpPercent() : m_conf.FuncParams.get_Item(4));
		bool p8 = m_conf.FuncParams.Count > 8 && m_conf.FuncParams.get_Item(8) == 1;
		battleActorEnv._0024yFd(p1: false);
		BattleActorBase p9;
		try
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (battleActorEnv._0024fgd(m_conf.FuncParams.get_Item(0), p6, p7, (int)m_owner._0024BGC(), m_charOwner._0024bGC(), battleGrid._0024DH().X, battleGrid._0024DH().Y, p5, out p9, out var p10, m_owner, p8))
			{
				BattleActorChar battleActorChar = (BattleActorChar)p9;
				_0024qp.Add(battleActorChar);
				battleActorChar._0024NkC();
				m_owner._0024QAb(m_owner, battleActorChar, 0, 0, null, m_conf.FuncParams.get_Item(3), Grid2D._0024KFb(m_skillPipeSelectGrid2._0024DH(), p1._0024DH()));
				m_charOwner._0024EjC(battleActorChar);
			}
			else
			{
				DebugUtility._0024WDb("TeleportAndSummonRush skillId:{0} summon failed:{1}", _0024wtC(), p10);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024hAb();
		}
		finally
		{
			battleActorEnv._0024yFd(p1: true);
		}
		battleActorEnv._0024zFd();
		if (p9 is BattleActorChar battleActorChar2 && !battleActorChar2._0024iGC() && !battleActorChar2._0024kkC())
		{
			_0024iGA(p1, m_skillPipeSelectGrid2, battleActorChar2);
		}
		battleActorEnv._0024Ngd();
	}

	private void _0024iGA(BattleGrid p1, BattleGrid p2, BattleActorChar p3)
	{
		int num = m_conf.FuncParams.get_Item(6);
		int num2 = ((m_conf.FuncParams.Count > 9) ? m_conf.FuncParams.get_Item(9) : 0);
		if (num == 0 && num2 == 0)
		{
			return;
		}
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p1, _0024kEA(p1), _0024KuC(p1, p2));
		List<BattleActorChar> list = new List<BattleActorChar>();
		BattleActorChar battleActorChar = null;
		int num3 = int.MaxValue;
		Grid2D grid2D = p1._0024DH();
		Grid2D p4 = p2._0024DH();
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar2 = item._0024JH();
			if (battleActorChar2 != null && !battleActorChar2._0024iGC() && !battleActorChar2._0024kkC() && !BattleTeamTypeRelationship._0024bYA(p3, battleActorChar2))
			{
				if (!list.Contains(battleActorChar2))
				{
					list.Add(battleActorChar2);
				}
				Grid2D grid2D2 = item._0024DH();
				int num4 = Grid2D._0024gFb(grid2D, grid2D2);
				if (num2 != 0 && num4 < num3 && Grid2D._0024iFb(grid2D, grid2D2) && Grid2D._0024jFb(grid2D, p4, grid2D, grid2D2))
				{
					battleActorChar = battleActorChar2;
					num3 = num4;
				}
			}
		}
		listUsePool._0024if();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		if (num2 != 0 && battleActorChar != null)
		{
			battleActorChar._0024AHC(num2, 1, -1, BufSrcType.SkillAttach, p3, this, null, null);
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_BlockBar);
		}
		foreach (BattleActorChar item2 in list)
		{
			if (num != 0 && !item2._0024iGC() && !item2._0024kkC())
			{
				item2._0024AHC(num, m_conf.FuncParams.get_Item(7), -1, BufSrcType.SkillAttach, p3, this, null, null);
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_BlockBar);
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
	}
}
