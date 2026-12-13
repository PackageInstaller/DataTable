using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndSummonRush(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillTeleportAndCastDirSkill(_1, _1)
{
	private readonly List<BattleActorChar> _0024gp = new List<BattleActorChar>();

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanSummon) || (m_conf.FuncParams.get_Item(2) == 1 && _0024gp.Exists((BattleActorChar battleActorChar) => !battleActorChar._0024MFC() && !battleActorChar._0024ojC())))
		{
			_1 = 1033;
			return false;
		}
		return m_env._0024gQC()._0024Rfd(m_owner._0024GFC(), 1, out _1);
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (_1 != null && _1._0024JH() == null)
		{
			return base._0024GSC(_1);
		}
		return false;
	}

	protected override bool _0024OtC(BattleGrid _1)
	{
		return _0024GSC(_1);
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		BattleGrid battleGrid = _1 ?? m_skillPipeSelectGrid;
		if (battleGrid == null || _1 == null || battleGrid == _1 || !Grid2D._0024cfb(battleGrid._0024DH(), _1._0024DH()) || !base._0024iSC(_1, _1, battleGrid))
		{
			return false;
		}
		Grid2D _2;
		return _0024tgA(battleGrid, _1, out _2) != null;
	}

	public override bool _0024qtC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024qtC(_1, _1, _1, out _1))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024gQC();
		if (!_0024iSC(battleActorEnv._0024tEd(_1), m_owner, battleActorEnv._0024tEd(_1)))
		{
			_1 = 1032;
			return false;
		}
		return true;
	}

	private BattleGrid _0024tgA(BattleGrid _1, BattleGrid _1, out Grid2D _1, bool _1 = false)
	{
		Grid2D grid2D = _1._0024DH();
		Grid2D grid2D2 = Grid2D._0024Efb(_1._0024DH(), grid2D);
		_1 = grid2D;
		int num = 0;
		ListUsePool<BattleGrid> listUsePool = _0024HEA(_1, _0024FEA(_1), _0024KtC(_1, _1));
		foreach (BattleGrid item in listUsePool)
		{
			Grid2D grid2D3 = item._0024DH();
			if (Grid2D._0024cfb(grid2D, grid2D3) && Grid2D._0024dfb(grid2D, Grid2D._0024efb(grid2D, grid2D2), grid2D, grid2D3))
			{
				int num2 = Grid2D._0024afb(grid2D, grid2D3);
				if (num2 > num)
				{
					num = num2;
					_1 = grid2D3;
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
		GridUtility._0024ef(m_env._0024gQC()._0024idd(), _1, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid == _1 || !battleGrid._0024gH(characterInfo.MoveType) || (battleGrid._0024JH() != null && (_1 || battleGrid._0024JH() != m_owner)))
			{
				return false;
			}
			if (characterInfo.IsGiantism)
			{
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						BattleGrid battleGrid2 = m_env._0024gQC()._0024tEd(Grid2D._0024efb(battleGrid._0024DH(), new Grid2D(i, j)));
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

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		IBattleActorEnv battleActorEnv = m_env._0024gQC();
		if (!_0024GSC(_1) || m_skillPipeSelectGrid2 == null || m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanSummon) || m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		m_owner._0024iab(m_owner);
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Aab(m_owner, _1._0024DH(), _1: true, actionProcessAttackBase?.m_id ?? 0, 0);
		battleActorEnv._0024fed(m_charOwner, _1._0024DH());
		_0024IeA(m_owner);
		m_charOwner._0024IiC(m_charOwner);
		m_charOwner._0024jiC(m_owner._0024AFC());
		_0024CDA();
		m_owner._0024Iab(m_owner);
		m_owner._0024Cab();
		if (m_owner._0024MFC() || m_charOwner._0024ojC())
		{
			return;
		}
		if (m_conf.FuncParams.get_Item(2) == 2)
		{
			foreach (BattleActorChar item in _0024gp)
			{
				if (!item._0024MFC() && !item._0024ojC())
				{
					item._0024OjC();
					item._0024Pab(item, true);
				}
			}
			_0024gp.Clear();
			m_owner._0024Cab();
		}
		BattleGrid battleGrid = _0024tgA(_1, m_skillPipeSelectGrid2, out var _2, _1: true);
		if (battleGrid == null)
		{
			battleActorEnv._0024Lfd();
			return;
		}
		PropertyUtil._0024Rf(out var _3, m_charOwner, m_conf.FuncParams.get_Item(5));
		int num = ((m_conf.FuncParams.get_Item(1) == 0) ? m_charOwner._0024bFC() : m_conf.FuncParams.get_Item(1));
		int num2 = ((m_conf.FuncParams.get_Item(4) == 0) ? m_owner.GetHpPercent() : m_conf.FuncParams.get_Item(4));
		battleActorEnv._0024wEd(_1: false);
		BattleActorBase _4;
		try
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (battleActorEnv._0024dfd(m_conf.FuncParams.get_Item(0), num, num2, (int)m_owner._0024gFC(), m_charOwner._0024FFC(), battleGrid._0024DH().X, battleGrid._0024DH().Y, _3, out _4, out var _5, m_owner))
			{
				BattleActorChar battleActorChar = (BattleActorChar)_4;
				_0024gp.Add(battleActorChar);
				battleActorChar._0024qjC();
				m_owner._0024mab(m_owner, battleActorChar, 0, 0, null, m_conf.FuncParams.get_Item(3), Grid2D._0024Efb(m_skillPipeSelectGrid2._0024DH(), _1._0024DH()), _1._0024DH(), _2);
				m_charOwner._0024IiC(battleActorChar);
			}
			else
			{
				DebugUtility._0024rdb("TeleportAndSummonRush skillId:{0} summon failed:{1}", _0024XsC(), _5);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024Cab();
		}
		finally
		{
			battleActorEnv._0024wEd(_1: true);
		}
		battleActorEnv._0024xEd();
		if (_4 is BattleActorChar battleActorChar2 && !battleActorChar2._0024MFC() && !battleActorChar2._0024ojC())
		{
			_0024TgA(_1, m_skillPipeSelectGrid2, battleActorChar2);
		}
		battleActorEnv._0024Lfd();
	}

	private void _0024TgA(BattleGrid _1, BattleGrid _1, BattleActorChar _1)
	{
		if (m_conf.FuncParams.get_Item(6) == 0)
		{
			return;
		}
		ListUsePool<BattleGrid> listUsePool = _0024HEA(_1, _0024FEA(_1), _0024KtC(_1, _1));
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC() && !BattleTeamTypeRelationship._0024hyA(_1, battleActorChar) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		listUsePool._0024if();
		foreach (BattleActorChar item2 in list)
		{
			if (!item2._0024MFC() && !item2._0024ojC())
			{
				item2._0024EGC(m_conf.FuncParams.get_Item(6), m_conf.FuncParams.get_Item(7), -1, BufSrcType.SkillAttach, _1, this, null, null);
			}
		}
	}
}
