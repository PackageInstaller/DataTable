using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndSummonRush(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillTeleportAndCastDirSkill(_1, _1)
{
	private readonly List<BattleActorChar> _0024Lp = new List<BattleActorChar>();

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon) || (m_conf.FuncParams.get_Item(2) == 1 && _0024Lp.Exists((BattleActorChar battleActorChar) => !battleActorChar._0024QbC() && !battleActorChar._0024sEC())))
		{
			_1 = 1033;
			return false;
		}
		return m_env._0024JmC()._0024PAd(m_owner._0024KbC(), 1, out _1);
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (_1 != null && _1._0024jH() == null)
		{
			return base._0024JoC(_1);
		}
		return false;
	}

	protected override bool _0024sOC(BattleGrid _1)
	{
		return _0024JoC(_1);
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		BattleGrid battleGrid = _1 ?? m_skillPipeSelectGrid;
		if (battleGrid == null || _1 == null || battleGrid == _1 || !Grid2D._0024Afb(battleGrid._0024dH(), _1._0024dH()) || !base._0024loC(_1, _1, battleGrid))
		{
			return false;
		}
		Grid2D _2;
		return _0024wgA(battleGrid, _1, out _2) != null;
	}

	public override bool _0024TOC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024TOC(_1, _1, _1, out _1))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024JmC();
		if (!_0024loC(battleActorEnv._0024rad(_1), m_owner, battleActorEnv._0024rad(_1)))
		{
			_1 = 1032;
			return false;
		}
		return true;
	}

	private BattleGrid _0024wgA(BattleGrid _1, BattleGrid _1, out Grid2D _1, bool _1 = false)
	{
		Grid2D grid2D = _1._0024dH();
		Grid2D grid2D2 = Grid2D._0024dfb(_1._0024dH(), grid2D);
		_1 = grid2D;
		int num = 0;
		ListUsePool<BattleGrid> listUsePool = _0024JEA(_1, _0024HEA(_1), _0024oOC(_1, _1));
		foreach (BattleGrid item in listUsePool)
		{
			Grid2D grid2D3 = item._0024dH();
			if (Grid2D._0024Afb(grid2D, grid2D3) && Grid2D._0024Bfb(grid2D, Grid2D._0024Cfb(grid2D, grid2D2), grid2D, grid2D3))
			{
				int num2 = Grid2D._0024YEb(grid2D, grid2D3);
				if (num2 > num)
				{
					num = num2;
					_1 = grid2D3;
				}
			}
		}
		listUsePool._0024Hf();
		if (num == 0)
		{
			return null;
		}
		ConfigDataCharacterInfo characterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_conf.FuncParams.get_Item(0));
		BattleGrid destGrid = null;
		GridUtility._0024Df(m_env._0024JmC()._0024gYC(), _1, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid == _1 || !battleGrid._0024FH(characterInfo.MoveType) || (battleGrid._0024jH() != null && (_1 || battleGrid._0024jH() != m_owner)))
			{
				return false;
			}
			if (characterInfo.IsGiantism)
			{
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						BattleGrid battleGrid2 = m_env._0024JmC()._0024rad(Grid2D._0024Cfb(battleGrid._0024dH(), new Grid2D(i, j)));
						if (battleGrid2 == null || battleGrid2._0024BH() == GridType.GridType_Invalid)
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

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		IBattleActorEnv battleActorEnv = m_env._0024JmC();
		if (!_0024JoC(_1) || m_skillPipeSelectGrid2 == null || m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon) || m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return;
		}
		m_owner._0024Gab(m_owner);
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024zZA(m_owner, _1._0024dH(), _1: true, actionProcessAttackBase?.m_id ?? 0, 0);
		battleActorEnv._0024dZC(m_charOwner, _1._0024dH());
		_0024KeA(m_owner);
		m_charOwner._0024nDC(m_charOwner);
		m_charOwner._0024NDC(m_owner._0024EbC());
		_0024fDA();
		m_owner._0024hab(m_owner);
		m_owner._0024bab();
		if (m_owner._0024QbC() || m_charOwner._0024sEC())
		{
			return;
		}
		if (m_conf.FuncParams.get_Item(2) == 2)
		{
			foreach (BattleActorChar item in _0024Lp)
			{
				if (!item._0024QbC() && !item._0024sEC())
				{
					item._0024SEC();
					item._0024oab(item, true);
				}
			}
			_0024Lp.Clear();
			m_owner._0024bab();
		}
		BattleGrid battleGrid = _0024wgA(_1, m_skillPipeSelectGrid2, out var _2, _1: true);
		if (battleGrid == null)
		{
			battleActorEnv._0024JAd();
			return;
		}
		PropertyUtil._0024rf(out var _3, m_charOwner, m_conf.FuncParams.get_Item(5));
		int num = ((m_conf.FuncParams.get_Item(1) == 0) ? m_charOwner._0024fbC() : m_conf.FuncParams.get_Item(1));
		int num2 = ((m_conf.FuncParams.get_Item(4) == 0) ? m_owner.GetHpPercent() : m_conf.FuncParams.get_Item(4));
		battleActorEnv._0024uad(_1: false);
		BattleActorBase _4;
		try
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (battleActorEnv._0024bAd(m_conf.FuncParams.get_Item(0), num, num2, (int)m_owner._0024kbC(), m_charOwner._0024JbC(), battleGrid._0024dH().X, battleGrid._0024dH().Y, _3, out _4, out var _5, m_owner))
			{
				BattleActorChar battleActorChar = (BattleActorChar)_4;
				_0024Lp.Add(battleActorChar);
				battleActorChar._0024uEC();
				m_owner._0024Kab(m_owner, battleActorChar, 0, 0, null, m_conf.FuncParams.get_Item(3), Grid2D._0024dfb(m_skillPipeSelectGrid2._0024dH(), _1._0024dH()), _1._0024dH(), _2);
				m_charOwner._0024nDC(battleActorChar);
			}
			else
			{
				DebugUtility._0024Pdb("TeleportAndSummonRush skillId:{0} summon failed:{1}", _0024AoC(), _5);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			m_owner._0024bab();
		}
		finally
		{
			battleActorEnv._0024uad(_1: true);
		}
		battleActorEnv._0024vad();
		if (_4 is BattleActorChar battleActorChar2 && !battleActorChar2._0024QbC() && !battleActorChar2._0024sEC())
		{
			_0024WgA(_1, m_skillPipeSelectGrid2, battleActorChar2);
		}
		battleActorEnv._0024JAd();
	}

	private void _0024WgA(BattleGrid _1, BattleGrid _1, BattleActorChar _1)
	{
		if (m_conf.FuncParams.get_Item(6) == 0)
		{
			return;
		}
		ListUsePool<BattleGrid> listUsePool = _0024JEA(_1, _0024HEA(_1), _0024oOC(_1, _1));
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGrid item in listUsePool)
		{
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC() && !BattleTeamTypeRelationship._0024FyA(_1, battleActorChar) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		listUsePool._0024Hf();
		foreach (BattleActorChar item2 in list)
		{
			if (!item2._0024QbC() && !item2._0024sEC())
			{
				item2._0024jcC(m_conf.FuncParams.get_Item(6), m_conf.FuncParams.get_Item(7), -1, BufSrcType.SkillAttach, _1, this, null, null);
			}
		}
	}
}
