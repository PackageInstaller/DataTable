using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacterInEffectTargets(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalWithOtherCharacterBase(p1, p2)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMoveFinal = new List<BattleActorChar>();

	protected readonly List<Grid2D> m_preservedGrids = new List<Grid2D>();

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		base._0024eTC(p1, p2, p3);
		m_preservedGrids.Clear();
		foreach (BattleActorChar item in ((IBattleActorCompOwner)m_charOwner)._0024OtC()._0024QVC())
		{
			if (!item._0024iGC())
			{
				m_preservedGrids.Add(item._0024GGC());
			}
		}
	}

	public override Dictionary<BattleActorChar, BattleGrid> _0024dUC(BattleGrid p1)
	{
		Dictionary<BattleActorChar, BattleGrid> destinations = new Dictionary<BattleActorChar, BattleGrid>();
		if (p1 == null || m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			return destinations;
		}
		BattleGrid ownerDestination = _0024XFA(p1);
		if (ownerDestination == null)
		{
			return destinations;
		}
		List<BattleActorChar> targets = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024FjA(p1))
		{
			if (item != null && item != m_owner && !item._0024kkC() && item._0024oGC() != null && !item._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !item._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && (_0024BgA() || !item._0024iGC()) && (BattleTeamTypeRelationship._0024bYA(m_owner, item) || (!item._0024xhC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune) && !item._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))) && !targets.Contains(item))
			{
				targets.Add(item);
			}
		}
		HashSet<BattleGrid> reservedGrids = new HashSet<BattleGrid> { ownerDestination };
		foreach (BattleActorChar target in targets)
		{
			GridUtility._0024ef(m_env._0024ERC()._0024ked(), ownerDestination._0024DH(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null || reservedGrids.Contains(battleGrid) || !battleGrid._0024gH(target._0024jI()))
				{
					return false;
				}
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null && !targets.Contains(battleActorChar) && (battleActorChar != m_owner || ownerDestination == m_owner._0024oGC()))
				{
					return false;
				}
				destinations.set_Item(target, battleGrid);
				reservedGrids.Add(battleGrid);
				return true;
			});
		}
		foreach (BattleActorChar item2 in targets)
		{
			if (!destinations.ContainsKey(item2))
			{
				destinations.set_Item(item2, item2._0024oGC());
			}
		}
		return destinations;
	}

	private List<BattleActorChar> _0024FjA(BattleGrid p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGridInfo4Attack item in _0024gTC(p1))
		{
			if (item.m_battleGrid._0024tH(m_conf.CanSelectFacilitie ? 2 : 0) is BattleActorChar battleActorChar && !battleActorChar._0024SHC(m_owner) && _0024SEA(battleActorChar._0024oGC(), m_conf.CastTargetFilterType) && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		if (p1 != m_owner._0024oGC())
		{
			int num = list.FindIndex((BattleActorChar battleActorChar2) => battleActorChar2._0024oGC() == p1);
			if (num > 0)
			{
				BattleActorChar value = list.get_Item(num);
				list.set_Item(num, list.get_Item(0));
				list.set_Item(0, value);
			}
		}
		return list;
	}

	protected override void _0024wTC(bool p1)
	{
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (!skillPipeTarget._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !skillPipeTarget._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && (BattleTeamTypeRelationship._0024bYA(m_owner, skillPipeTarget) || (!skillPipeTarget._0024xhC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune) && !skillPipeTarget._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))) && (_0024BgA() || !skillPipeTarget._0024iGC()))
			{
				m_targetsPassiveMove.Add((BattleActorChar)skillPipeTarget);
			}
		}
		Dictionary<int, BattleGrid> actorId2Grid = new Dictionary<int, BattleGrid>();
		List<BattleGrid> destGrids = new List<BattleGrid>();
		foreach (BattleActorChar target in m_targetsPassiveMove)
		{
			GridUtility._0024ef(m_env._0024ERC()._0024ked(), m_owner._0024GGC(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (m_owner._0024oGC() == battleGrid)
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
					actorId2Grid.Add(target._0024wgC(), battleGrid);
					destGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			if (actorId2Grid.TryGetValue(item._0024wgC(), out var value) && value != item._0024oGC())
			{
				m_targetsPassiveMoveFinal.Add(item);
			}
		}
		IBattleActorEnv battleActorEnv = _0024wdA();
		foreach (BattleActorChar item2 in m_targetsPassiveMoveFinal)
		{
			battleActorEnv._0024hfd(item2, Grid2D.Null);
		}
		foreach (BattleActorChar item3 in m_targetsPassiveMoveFinal)
		{
			if (!actorId2Grid.TryGetValue(item3._0024wgC(), out var value2))
			{
				value2 = item3._0024oGC();
			}
			m_owner._0024cAb(item3, value2._0024DH(), p4: false, 0, 0, p1);
			m_env._0024ERC()._0024hfd(item3, value2._0024DH());
			_0024neA(item3);
			m_charOwner._0024EjC(item3);
			m_charOwner._0024fjC(item3._0024wgC());
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_targetsPassiveMoveFinal.Clear();
	}

	private bool _0024BgA()
	{
		if (m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) == 1)
		{
			return true;
		}
		return false;
	}
}
