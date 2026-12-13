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

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (!m_skillPipeTargetList.Any())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		foreach (BattleActorBase targetToDuplicate in m_skillPipeTargetList)
		{
			if (DuplicateCountMax > 0 && num >= DuplicateCountMax)
			{
				break;
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleGrid summonDestGrid = null;
			BattleActorChar battleActorChar = (BattleActorChar)targetToDuplicate;
			BattleGrid[,] array = m_env._0024JmC()._0024gYC();
			Grid2D grid2D = m_owner._0024pbC();
			GridUtility._0024Df(array, grid2D, 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid != null && battleGrid._0024jH() == null && battleGrid._0024fH((BattleActorChar)targetToDuplicate))
				{
					DebugUtility._0024Odb("ActorSkillSummonDuplicatedCharacter, actor loc:{0}, select loc:{1}, summon loc:{2}", m_owner._0024pbC(), _1._0024dH(), battleGrid._0024dH());
					summonDestGrid = battleGrid;
					return true;
				}
				return false;
			});
			if (summonDestGrid == null)
			{
				continue;
			}
			BattleActorBase battleActorBase = _0024JgA(summonDestGrid, battleActorChar._0024mI()._0024LFb(), _0024a);
			if (battleActorBase != null)
			{
				m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024IaC();
				BattleActorChar battleActorChar2 = battleActorBase as BattleActorChar;
				m_charOwner._0024nDC(battleActorChar2);
				if (BuffIdToBeSummoned != 0)
				{
					battleActorBase._0024jcC(BuffIdToBeSummoned, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
				if (_0024A)
				{
					battleActorChar2._0024uEC();
					m_charOwner._0024uEC();
				}
				num++;
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024TdA()._0024JAd();
	}

	protected override int _0024lpC(int _1 = 0)
	{
		return m_conf.FuncParams.get_Item(0);
	}

	protected override int _0024LpC(int _1 = 0)
	{
		_0024kgA(2, out var _2);
		return _2;
	}

	protected override int _0024mpC(int _1 = 0)
	{
		return 0;
	}

	protected override int _0024MpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3 && m_conf.FuncParams.get_Item(3) >= 0)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return (int)m_owner._0024kbC();
	}

	protected override bool _0024npC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
