using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacterInEffectTargets(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalWithOtherCharacterBase(_1, _1)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMoveFinal = new List<BattleActorChar>();

	protected readonly List<Grid2D> m_preservedGrids = new List<Grid2D>();

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024IoC(_1, _1, _1);
		m_preservedGrids.Clear();
		foreach (BattleActorChar item in ((IBattleActorCompOwner)m_charOwner)._0024tNC()._0024NqC())
		{
			if (!item._0024QbC())
			{
				m_preservedGrids.Add(item._0024pbC());
			}
		}
	}

	protected override void _0024ZoC(bool _1)
	{
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (!skillPipeTarget._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !skillPipeTarget._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && (BattleTeamTypeRelationship._0024FyA(m_owner, skillPipeTarget) || (!skillPipeTarget._0024FcC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune) && !skillPipeTarget._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))) && (_0024sFA() || !skillPipeTarget._0024QbC()))
			{
				m_targetsPassiveMove.Add((BattleActorChar)skillPipeTarget);
			}
		}
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in m_targetsPassiveMove)
		{
			GridUtility._0024Df(m_env._0024JmC()._0024gYC(), m_owner._0024pbC(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (m_owner._0024WbC() == battleGrid)
				{
					return false;
				}
				if (battleGrid._0024jH() != null && !m_targetsPassiveMove.Contains(battleGrid._0024jH()))
				{
					return false;
				}
				if (destGrids.Contains(battleGrid))
				{
					return false;
				}
				if (m_preservedGrids.Contains(battleGrid._0024dH()) && battleGrid._0024jH() == null)
				{
					return false;
				}
				if (battleGrid._0024FH(target._0024jI()))
				{
					actorId2Grid.Add(target._0024EbC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			if (actorId2Grid.TryGetValue(item._0024EbC(), out var value) && value != item._0024WbC())
			{
				m_targetsPassiveMoveFinal.Add(item);
			}
		}
		IBattleActorEnv battleActorEnv = _0024TdA();
		foreach (BattleActorChar item2 in m_targetsPassiveMoveFinal)
		{
			battleActorEnv._0024dZC(item2, Grid2D.Null);
		}
		foreach (BattleActorChar item3 in m_targetsPassiveMoveFinal)
		{
			if (!actorId2Grid.TryGetValue(item3._0024EbC(), out var value2))
			{
				value2 = item3._0024WbC();
			}
			m_owner._0024wZA(item3, value2._0024dH(), _1: false, 0, 0, _1);
			m_env._0024JmC()._0024dZC(item3, value2._0024dH());
			_0024KeA(item3);
			m_charOwner._0024nDC(item3);
			m_charOwner._0024NDC(item3._0024EbC());
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_targetsPassiveMoveFinal.Clear();
	}

	private bool _0024sFA()
	{
		if (m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) == 1)
		{
			return true;
		}
		return false;
	}
}
