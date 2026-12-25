using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandomMultiNearby : ActorSkillSummonBase
{
	private readonly List<UTuple<int, int, BattleGrid>> _0024pp = new List<UTuple<int, int, BattleGrid>>();

	private readonly List<UTuple<int, int>> _0024Pp = new List<UTuple<int, int>>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected bool CanDuplicate => m_conf.FuncParams.get_Item(0) == 0;

	public ActorSkillSummonRandomMultiNearby(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		for (int i = 8; i < m_conf.FuncParams.Count; i += 2)
		{
			int p3 = m_conf.FuncParams.get_Item(i);
			int p4 = ((i + 1 < m_conf.FuncParams.Count) ? m_conf.FuncParams.get_Item(i + 1) : 0);
			_0024Pp.Add(new UTuple<int, int>(p3, p4));
		}
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		BattleGrid[,] p4 = m_env._0024ERC()._0024ked();
		Grid2D p5 = p1?._0024DH() ?? m_owner._0024GGC();
		List<UTuple<int, int>> list = new List<UTuple<int, int>>();
		list.AddRange(_0024Pp);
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
			int index = m_env._0024ERC()._0024Rgd(list.Count);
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
		GridUtility._0024ef(p4, p5, candidateCharInfos.Count, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid._0024JH() != null)
			{
				return false;
			}
			for (int j = 0; j < candidateCharInfos.Count; j++)
			{
				if (battleGrid._0024gH(candidateCharInfos.get_Item(j).Item1.MoveType))
				{
					int iD = candidateCharInfos.get_Item(j).Item1.ID;
					int item3 = candidateCharInfos.get_Item(j).Item2;
					_0024pp.Add(new UTuple<int, int, BattleGrid>(iD, item3, battleGrid));
					candidateCharInfos.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
		return _0024pp.Any();
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024TuC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		IBattleActorEnv battleActorEnv = _0024wdA();
		bool flag = false;
		try
		{
			battleActorEnv._0024yFd(p1: false);
			flag = true;
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (UTuple<int, int, BattleGrid> item4 in _0024pp)
			{
				int item = item4.Item1;
				int item2 = item4.Item2;
				BattleGrid item3 = item4.Item3;
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleActorBase battleActorBase = _0024UgA(item3, item, item2);
				if (battleActorBase != null)
				{
					m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024ZfC();
					m_charOwner._0024EjC(battleActorBase as BattleActorChar);
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			_0024pp.Clear();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			battleActorEnv._0024yFd(p1: true);
			flag = false;
			battleActorEnv._0024zFd();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024yFd(p1: true);
			}
		}
		battleActorEnv._0024Ngd();
	}

	protected override int _0024iUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024iUC(p1);
	}

	protected override bool _0024KUC(BattleGrid p1, int p2 = 0)
	{
		return true;
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024pp.Clear();
	}

	protected override int _0024lUC(int p1 = 0)
	{
		return _0024pp.get_Item(0).Item1;
	}

	protected override int _0024IUC(int p1 = 0)
	{
		_0024VgA(5, out var p2);
		return p2;
	}

	protected override int _0024jUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024JUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024BGC();
	}
}
