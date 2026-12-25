using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttractNearby : ActorSkillNonNormalAttackBase
{
	[CompilerGenerated]
	private int _0024hO;

	public int CenterMode
	{
		[CompilerGenerated]
		get
		{
			return _0024hO;
		}
		[CompilerGenerated]
		private set
		{
			_0024hO = value;
		}
	}

	public ActorSkillAttractNearby(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		CenterMode = ((m_conf.FuncParams.Count > 0) ? m_conf.FuncParams.get_Item(0) : 0);
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase castProcess = _0024TuC();
		BattleGrid[,] p4 = m_env._0024ERC()._0024ked();
		Grid2D p5 = p1?._0024DH() ?? m_owner._0024GGC();
		if (CenterMode != 0 && CenterMode == 1)
		{
			p5 = m_owner._0024GGC();
		}
		List<BattleActorBase> candidateActors = new List<BattleActorBase>();
		for (int i = 0; i < m_skillPipeTargetList.Count; i++)
		{
			if (!m_skillPipeTargetList.get_Item(i)._0024iGC())
			{
				BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(i);
				if (!battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && (BattleTeamTypeRelationship._0024bYA(m_owner, battleActorBase) || !battleActorBase._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
				{
					candidateActors.Add(m_skillPipeTargetList.get_Item(i));
				}
			}
		}
		int count = candidateActors.Count;
		GridUtility._0024ef(p4, p5, count, (BattleGrid battleGrid) =>
		{
			if (battleGrid == null || battleGrid._0024JH() != null)
			{
				return false;
			}
			for (int j = 0; j < candidateActors.Count; j++)
			{
				if (battleGrid._0024gH((candidateActors.get_Item(j) as BattleActorChar)._0024jI()))
				{
					castProcess._0024Qab(candidateActors.get_Item(j)._0024wgC());
					m_owner._0024cAb(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024DH(), p4: false, 0, 0);
					m_env._0024ERC()._0024hfd(candidateActors.get_Item(j) as BattleActorChar, battleGrid._0024DH());
					_0024neA(candidateActors.get_Item(j));
					if (m_skillPipeSelectGrid2 != null)
					{
						m_owner._0024fAb(candidateActors.get_Item(j), m_skillPipeSelectGrid2._0024DH(), p4: false, (castProcess != null) ? castProcess.m_id : 0, 0);
					}
					m_charOwner._0024EjC(candidateActors.get_Item(j) as BattleActorChar);
					m_charOwner._0024fjC(candidateActors.get_Item(j)._0024wgC());
					candidateActors.RemoveAt(j);
					return true;
				}
			}
			return false;
		});
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
	}
}
