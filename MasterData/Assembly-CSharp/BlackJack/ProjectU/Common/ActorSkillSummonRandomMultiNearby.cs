using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandomMultiNearby : ActorSkillSummonBase
{
	private readonly List<UTuple<int, int, BattleGrid>> _0024Kp = new List<UTuple<int, int, BattleGrid>>();

	private readonly List<UTuple<int, int>> _0024lp = new List<UTuple<int, int>>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected bool CanDuplicate => m_conf.FuncParams.get_Item(0) == 0;

	public ActorSkillSummonRandomMultiNearby(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		for (int i = 8; i < m_conf.FuncParams.Count; i += 2)
		{
			int num = m_conf.FuncParams.get_Item(i);
			int num2 = ((i + 1 < m_conf.FuncParams.Count) ? m_conf.FuncParams.get_Item(i + 1) : 0);
			_0024lp.Add(new UTuple<int, int>(num, num2));
		}
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		BattleGrid[,] array = m_env._0024JmC()._0024gYC();
		Grid2D grid2D = _1?._0024dH() ?? m_owner._0024pbC();
		List<UTuple<int, int>> list = new List<UTuple<int, int>>();
		list.AddRange(_0024lp);
		int num = SummonActorCountMax;
		if (!CanDuplicate)
		{
			num = ((list.Count < SummonActorCountMax) ? list.Count : SummonActorCountMax);
		}
		List<UTuple<ConfigDataCharacterInfo, int>> candidateCharInfos = new List<UTuple<ConfigDataCharacterInfo, int>>();
		for (int i = 0; i < num; i++)
		{
			if (!list.Any())
			{
				break;
			}
			int index = m_env._0024JmC()._0024NAd(list.Count);
			int item = list.get_Item(index).Item1;
			int item2 = list.get_Item(index).Item2;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			if (configDataCharacterInfo != null)
			{
				candidateCharInfos.Add(new UTuple<ConfigDataCharacterInfo, int>(configDataCharacterInfo, item2));
			}
			if (!CanDuplicate)
			{
				list.RemoveAt(index);
			}
		}
		GridUtility._0024Df(array, grid2D, candidateCharInfos.Count, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid._0024jH() != null)
			{
				return false;
			}
			for (int j = 0; j < candidateCharInfos.Count; j++)
			{
				if (battleGrid._0024FH(candidateCharInfos.get_Item(j).Item1.MoveType))
				{
					int iD = candidateCharInfos.get_Item(j).Item1.ID;
					int item3 = candidateCharInfos.get_Item(j).Item2;
					_0024Kp.Add(new UTuple<int, int, BattleGrid>(iD, item3, battleGrid));
					candidateCharInfos.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
		return _0024Kp.Any();
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024xOC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		IBattleActorEnv battleActorEnv = _0024TdA();
		bool flag = false;
		try
		{
			battleActorEnv._0024uad(_1: false);
			flag = true;
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (UTuple<int, int, BattleGrid> item4 in _0024Kp)
			{
				int item = item4.Item1;
				int item2 = item4.Item2;
				BattleGrid item3 = item4.Item3;
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleActorBase battleActorBase = _0024jgA(item3, item, item2);
				if (battleActorBase != null)
				{
					m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024IaC();
					m_charOwner._0024nDC(battleActorBase as BattleActorChar);
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			_0024Kp.Clear();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			battleActorEnv._0024uad(_1: true);
			flag = false;
			battleActorEnv._0024vad();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024uad(_1: true);
			}
		}
		battleActorEnv._0024JAd();
	}

	protected override int _0024lpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024lpC(_1);
	}

	protected override bool _0024NpC(BattleGrid _1, int _1 = 0)
	{
		return true;
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024Kp.Clear();
	}

	protected override int _0024opC(int _1 = 0)
	{
		return _0024Kp.get_Item(0).Item1;
	}

	protected override int _0024LpC(int _1 = 0)
	{
		_0024kgA(5, out var _2);
		return _2;
	}

	protected override int _0024mpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024MpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024kbC();
	}
}
