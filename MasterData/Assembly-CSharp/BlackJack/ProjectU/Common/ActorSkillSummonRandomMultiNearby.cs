using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandomMultiNearby : ActorSkillSummonBase
{
	private readonly List<UTuple<int, int, BattleGrid>> _0024fp = new List<UTuple<int, int, BattleGrid>>();

	private readonly List<UTuple<int, int>> _0024Fp = new List<UTuple<int, int>>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected bool CanDuplicate => m_conf.FuncParams.get_Item(0) == 0;

	public ActorSkillSummonRandomMultiNearby(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		for (int i = 8; i < m_conf.FuncParams.Count; i += 2)
		{
			int num = m_conf.FuncParams.get_Item(i);
			int num2 = ((i + 1 < m_conf.FuncParams.Count) ? m_conf.FuncParams.get_Item(i + 1) : 0);
			_0024Fp.Add(new UTuple<int, int>(num, num2));
		}
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		BattleGrid[,] array = m_env._0024gQC()._0024idd();
		Grid2D grid2D = _1?._0024DH() ?? m_owner._0024lFC();
		List<UTuple<int, int>> list = new List<UTuple<int, int>>();
		list.AddRange(_0024Fp);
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
			int index = m_env._0024gQC()._0024Pfd(list.Count);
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
		GridUtility._0024ef(array, grid2D, candidateCharInfos.Count, (BattleGrid battleGrid) =>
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
					_0024fp.Add(new UTuple<int, int, BattleGrid>(iD, item3, battleGrid));
					candidateCharInfos.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
		return _0024fp.Any();
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024TtC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		IBattleActorEnv battleActorEnv = _0024rdA();
		bool flag = false;
		try
		{
			battleActorEnv._0024wEd(_1: false);
			flag = true;
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (UTuple<int, int, BattleGrid> item4 in _0024fp)
			{
				int item = item4.Item1;
				int item2 = item4.Item2;
				BattleGrid item3 = item4.Item3;
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				BattleActorBase battleActorBase = _0024ggA(item3, item, item2);
				if (battleActorBase != null)
				{
					m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
					battleActorBase._0024eEC();
					m_charOwner._0024IiC(battleActorBase as BattleActorChar);
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
			_0024fp.Clear();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			battleActorEnv._0024wEd(_1: true);
			flag = false;
			battleActorEnv._0024xEd();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024wEd(_1: true);
			}
		}
		battleActorEnv._0024Lfd();
	}

	protected override int _0024HTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024HTC(_1);
	}

	protected override bool _0024kTC(BattleGrid _1, int _1 = 0)
	{
		return true;
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024fp.Clear();
	}

	protected override int _0024KTC(int _1 = 0)
	{
		return _0024fp.get_Item(0).Item1;
	}

	protected override int _0024iTC(int _1 = 0)
	{
		_0024hgA(5, out var _2);
		return _2;
	}

	protected override int _0024ITC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024jTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024gFC();
	}
}
