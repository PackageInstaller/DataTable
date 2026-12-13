using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttractNearby : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024FO;

	public int CenterMode
	{
		[CompilerGenerated]
		get
		{
			return _0024FO;
		}
		[CompilerGenerated]
		private set
		{
			_0024FO = value;
		}
	}

	public ActorSkillAttractNearby(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		CenterMode = ((m_conf.FuncParams.Count > 0) ? m_conf.FuncParams.get_Item(0) : 0);
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase castProcess = _0024xOC();
		BattleGrid[,] array = m_env._0024JmC()._0024gYC();
		Grid2D grid2D = _1?._0024dH() ?? m_owner._0024pbC();
		if (CenterMode != 0 && CenterMode == 1)
		{
			grid2D = m_owner._0024pbC();
		}
		List<BattleActorBase> candidateActors = new List<BattleActorBase>();
		for (int i = 0; i < m_skillPipeTargetList.Count; i++)
		{
			if (!m_skillPipeTargetList.get_Item(i)._0024QbC())
			{
				BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(i);
				if (!battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024FyA(m_owner, battleActorBase) || !battleActorBase._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
				{
					candidateActors.Add(m_skillPipeTargetList.get_Item(i));
				}
			}
		}
		int count = candidateActors.Count;
		GridUtility._0024Df(array, grid2D, count, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid._0024jH() != null)
			{
				return false;
			}
			for (int j = 0; j < candidateActors.Count; j++)
			{
				if (battleGrid._0024FH((candidateActors.get_Item(j) as BattleActorChar)._0024jI()))
				{
					castProcess._0024KZA(candidateActors.get_Item(j)._0024EbC());
					m_owner._0024wZA(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024dH(), _1: false, 0, 0);
					m_env._0024JmC()._0024dZC(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024dH());
					_0024KeA(candidateActors.get_Item(j));
					if (m_skillPipeSelectGrid2 != null)
					{
						m_owner._0024zZA(candidateActors.get_Item(j), m_skillPipeSelectGrid2._0024dH(), _1: false, (castProcess != null) ? castProcess.m_id : 0, 0);
					}
					m_charOwner._0024nDC(candidateActors.get_Item(j) as BattleActorChar);
					m_charOwner._0024NDC(candidateActors.get_Item(j)._0024EbC());
					candidateActors.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
	}
}
