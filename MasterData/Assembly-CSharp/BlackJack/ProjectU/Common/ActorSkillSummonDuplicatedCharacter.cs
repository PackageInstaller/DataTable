using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonDuplicatedCharacter : ActorSkillSummonBase
{
	protected int BuffIdToBeSummoned
	{
		get
		{
			if (m_conf.FuncParams.Count > 4 && m_conf.FuncParams.get_Item(4) >= 0)
			{
				return m_conf.FuncParams.get_Item(4);
			}
			return 0;
		}
	}

	protected int DuplicateCountMax
	{
		get
		{
			if (m_conf.FuncParams.Count > 5 && m_conf.FuncParams.get_Item(5) >= 0)
			{
				return m_conf.FuncParams.get_Item(5);
			}
			return -1;
		}
	}

	private int _0024a
	{
		get
		{
			if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
			{
				return m_conf.FuncParams.get_Item(6);
			}
			return 0;
		}
	}

	private bool _0024A
	{
		get
		{
			if (m_conf.FuncParams.Count > 7)
			{
				return m_conf.FuncParams.get_Item(7) > 0;
			}
			return false;
		}
	}

	public ActorSkillSummonDuplicatedCharacter(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (!m_skillPipeTargetList.Any())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		foreach (BattleActorBase targetToDuplicate in m_skillPipeTargetList)
		{
			if (DuplicateCountMax > 0 && num >= DuplicateCountMax)
			{
				break;
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleGrid summonDestGrid = null;
			BattleActorChar battleActorChar = (BattleActorChar)targetToDuplicate;
			BattleGrid[,] p4 = m_env._0024ERC()._0024ked();
			Grid2D p5 = m_owner._0024GGC();
			GridUtility._0024ef(p4, p5, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid != null && battleGrid._0024JH() == null && battleGrid._0024FH((BattleActorChar)targetToDuplicate))
				{
					DebugUtility._0024VDb("ActorSkillSummonDuplicatedCharacter, actor loc:{0}, select loc:{1}, summon loc:{2}", m_owner._0024GGC(), p1._0024DH(), battleGrid._0024DH());
					summonDestGrid = battleGrid;
					return true;
				}
				return false;
			});
			if (summonDestGrid == null)
			{
				continue;
			}
			BattleActorBase battleActorBase = _0024vgA(summonDestGrid, battleActorChar._0024mI()._0024tgb(), _0024a);
			if (battleActorBase != null)
			{
				m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024ZfC();
				BattleActorChar battleActorChar2 = battleActorBase as BattleActorChar;
				m_charOwner._0024EjC(battleActorChar2);
				if (BuffIdToBeSummoned != 0)
				{
					battleActorBase._0024AHC(BuffIdToBeSummoned, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				if (_0024A)
				{
					battleActorChar2._0024mkC();
					m_charOwner._0024mkC();
				}
				num++;
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024wdA()._0024Ngd();
	}

	protected override int _0024iUC(int p1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected override int _0024IUC(int p1 = 0)
	{
		_0024VgA(2, out var p2);
		return p2;
	}

	protected override int _0024jUC(int p1 = 0)
	{
		return 0;
	}

	protected override int _0024JUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 3 && m_conf.FuncParams.get_Item(3) >= 0)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return (int)m_owner._0024BGC();
	}

	protected override bool _0024kUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
