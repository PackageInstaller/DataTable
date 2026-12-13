using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacterInEffectTargets(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalWithOtherCharacterBase(_1, _1)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMoveFinal = new List<BattleActorChar>();

	protected readonly List<Grid2D> m_preservedGrids = new List<Grid2D>();

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024FSC(_1, _1, _1);
		m_preservedGrids.Clear();
		foreach (BattleActorChar item in ((IBattleActorCompOwner)m_charOwner)._0024qsC()._0024qUC())
		{
			if (!item._0024MFC())
			{
				m_preservedGrids.Add(item._0024lFC());
			}
		}
	}

	protected override void _0024wSC(bool _1)
	{
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (!skillPipeTarget._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !skillPipeTarget._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && (BattleTeamTypeRelationship._0024hyA(m_owner, skillPipeTarget) || (!skillPipeTarget._0024bGC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune) && !skillPipeTarget._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))) && (_0024PFA() || !skillPipeTarget._0024MFC()))
			{
				m_targetsPassiveMove.Add((BattleActorChar)skillPipeTarget);
			}
		}
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in m_targetsPassiveMove)
		{
			GridUtility._0024ef(m_env._0024gQC()._0024idd(), m_owner._0024lFC(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (m_owner._0024SFC() == battleGrid)
				{
					return false;
				}
				if (battleGrid._0024JH() != null && !m_targetsPassiveMove.Contains(battleGrid._0024JH()))
				{
					return false;
				}
				if (destGrids.Contains(battleGrid))
				{
					return false;
				}
				if (m_preservedGrids.Contains(battleGrid._0024DH()) && battleGrid._0024JH() == null)
				{
					return false;
				}
				if (battleGrid._0024gH(target._0024jI()))
				{
					actorId2Grid.Add(target._0024AFC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			if (actorId2Grid.TryGetValue(item._0024AFC(), out var value) && value != item._0024SFC())
			{
				m_targetsPassiveMoveFinal.Add(item);
			}
		}
		IBattleActorEnv battleActorEnv = _0024rdA();
		foreach (BattleActorChar item2 in m_targetsPassiveMoveFinal)
		{
			battleActorEnv._0024fed(item2, Grid2D.Null);
		}
		foreach (BattleActorChar item3 in m_targetsPassiveMoveFinal)
		{
			if (!actorId2Grid.TryGetValue(item3._0024AFC(), out var value2))
			{
				value2 = item3._0024SFC();
			}
			m_owner._0024XZA(item3, value2._0024DH(), _1: false, 0, 0, _1);
			m_env._0024gQC()._0024fed(item3, value2._0024DH());
			_0024IeA(item3);
			m_charOwner._0024IiC(item3);
			m_charOwner._0024jiC(item3._0024AFC());
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_targetsPassiveMoveFinal.Clear();
	}

	private bool _0024PFA()
	{
		if (m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) == 1)
		{
			return true;
		}
		return false;
	}
}
