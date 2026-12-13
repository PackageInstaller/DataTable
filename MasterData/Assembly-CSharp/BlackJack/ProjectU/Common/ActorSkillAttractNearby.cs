using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttractNearby : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024Zo;

	public int CenterMode
	{
		[CompilerGenerated]
		get
		{
			return _0024Zo;
		}
		[CompilerGenerated]
		private set
		{
			_0024Zo = value;
		}
	}

	public ActorSkillAttractNearby(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		CenterMode = ((m_conf.FuncParams.Count > 0) ? m_conf.FuncParams.get_Item(0) : 0);
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase castProcess = _0024TtC();
		BattleGrid[,] array = m_env._0024gQC()._0024idd();
		Grid2D grid2D = _1?._0024DH() ?? m_owner._0024lFC();
		if (CenterMode != 0 && CenterMode == 1)
		{
			grid2D = m_owner._0024lFC();
		}
		List<BattleActorBase> candidateActors = new List<BattleActorBase>();
		for (int i = 0; i < m_skillPipeTargetList.Count; i++)
		{
			if (!m_skillPipeTargetList.get_Item(i)._0024MFC())
			{
				BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(i);
				if (!battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024hyA(m_owner, battleActorBase) || !battleActorBase._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
				{
					candidateActors.Add(m_skillPipeTargetList.get_Item(i));
				}
			}
		}
		int count = candidateActors.Count;
		GridUtility._0024ef(array, grid2D, count, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid._0024JH() != null)
			{
				return false;
			}
			for (int j = 0; j < candidateActors.Count; j++)
			{
				if (battleGrid._0024gH((candidateActors.get_Item(j) as BattleActorChar)._0024jI()))
				{
					castProcess._0024mZA(candidateActors.get_Item(j)._0024AFC());
					m_owner._0024XZA(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024DH(), _1: false, 0, 0);
					m_env._0024gQC()._0024fed(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024DH());
					_0024IeA(candidateActors.get_Item(j));
					if (m_skillPipeSelectGrid2 != null)
					{
						m_owner._0024Aab(candidateActors.get_Item(j), m_skillPipeSelectGrid2._0024DH(), _1: false, (castProcess != null) ? castProcess.m_id : 0, 0);
					}
					m_charOwner._0024IiC(candidateActors.get_Item(j) as BattleActorChar);
					m_charOwner._0024jiC(candidateActors.get_Item(j)._0024AFC());
					candidateActors.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
	}
}
