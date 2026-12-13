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

	public ActorSkillSummonDuplicatedCharacter(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (!m_skillPipeTargetList.Any())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		foreach (BattleActorBase targetToDuplicate in m_skillPipeTargetList)
		{
			if (DuplicateCountMax > 0 && num >= DuplicateCountMax)
			{
				break;
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleGrid summonDestGrid = null;
			BattleActorChar battleActorChar = (BattleActorChar)targetToDuplicate;
			BattleGrid[,] array = m_env._0024gQC()._0024idd();
			Grid2D grid2D = m_owner._0024lFC();
			GridUtility._0024ef(array, grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid != null && battleGrid._0024JH() == null && battleGrid._0024FH((BattleActorChar)targetToDuplicate))
				{
					DebugUtility._0024qdb("ActorSkillSummonDuplicatedCharacter, actor loc:{0}, select loc:{1}, summon loc:{2}", m_owner._0024lFC(), _1._0024DH(), battleGrid._0024DH());
					summonDestGrid = battleGrid;
					return true;
				}
				return false;
			});
			if (summonDestGrid == null)
			{
				continue;
			}
			BattleActorBase battleActorBase = _0024GgA(summonDestGrid, battleActorChar._0024mI()._0024nFb(), _0024a);
			if (battleActorBase != null)
			{
				m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024eEC();
				BattleActorChar battleActorChar2 = battleActorBase as BattleActorChar;
				m_charOwner._0024IiC(battleActorChar2);
				if (BuffIdToBeSummoned != 0)
				{
					battleActorBase._0024EGC(BuffIdToBeSummoned, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				if (_0024A)
				{
					battleActorChar2._0024qjC();
					m_charOwner._0024qjC();
				}
				num++;
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024rdA()._0024Lfd();
	}

	protected override int _0024HTC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected override int _0024iTC(int _1 = 0)
	{
		_0024hgA(2, out var _2);
		return _2;
	}

	protected override int _0024ITC(int _1 = 0)
	{
		return 0;
	}

	protected override int _0024jTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3 && m_conf.FuncParams.get_Item(3) >= 0)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return (int)m_owner._0024gFC();
	}

	protected override bool _0024JTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
