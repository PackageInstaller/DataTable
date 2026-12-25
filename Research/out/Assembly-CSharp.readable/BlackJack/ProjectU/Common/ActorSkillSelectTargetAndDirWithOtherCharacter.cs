using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSelectTargetAndDirWithOtherCharacter(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillSelectTargetAndDir(p1, p2)
{
	private readonly List<BattleActorChar> _0024mp = new List<BattleActorChar>();

	private readonly Dictionary<BattleActorChar, Grid2D> _0024Mp = new Dictionary<BattleActorChar, Grid2D>();

	protected override void _0024tTC()
	{
		base._0024tTC();
		_0024mp.AddRange(_0024SgA(m_skillPipeSelectGrid));
		_0024TgA(_0024mp, m_skillPipeSelectGrid, m_skillPipeSelectGrid2, _0024Mp);
		if (m_conf.FuncParams.get_Item(6) != 1)
		{
			return;
		}
		if (!m_skillPipeTargetList.Contains(m_charOwner))
		{
			m_skillPipeTargetList.Add(m_charOwner);
		}
		foreach (BattleActorChar item in _0024mp)
		{
			if (!m_skillPipeTargetList.Contains(item))
			{
				m_skillPipeTargetList.Add(item);
			}
		}
	}

	protected override void _0024QTC()
	{
		base._0024QTC();
		foreach (BattleActorChar item in _0024mp)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024wgC());
		}
	}

	public override Dictionary<BattleActorChar, BattleGrid> _0024lTC(BattleGrid p1, BattleGrid p2)
	{
		List<BattleActorChar> list = _0024SgA(p1);
		Dictionary<BattleActorChar, Grid2D> dictionary = new Dictionary<BattleActorChar, Grid2D>();
		_0024TgA(list, p1, p2, dictionary);
		if (dictionary.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyActorLandingDestinations;
		}
		return ActorSkillHelper._0024KFA(_0024wdA(), list, dictionary);
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = base._0024muC(p1, p2, p3);
		if (m_conf.FuncParams.get_Item(6) != 1)
		{
			return list;
		}
		if (!list.Contains(m_charOwner))
		{
			list.Add(m_charOwner);
		}
		foreach (BattleActorChar item in _0024SgA(p2))
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected override void _0024wTC(bool p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024mp)
		{
			if (_0024tgA(item) && _0024Mp.ContainsKey(item))
			{
				list.Add(item);
			}
		}
		Dictionary<BattleActorChar, BattleGrid> p2 = ActorSkillHelper._0024KFA(_0024wdA(), list, _0024Mp);
		ActorSkillHelper._0024MFA(this, list, p2, m_conf.FuncParams.get_Item(3) == 1);
		if (m_conf.FuncParams.get_Item(5) <= 0)
		{
			return;
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024AHC(m_conf.FuncParams.get_Item(5), 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	private List<BattleActorChar> _0024SgA(BattleGrid p1)
	{
		if (p1 == null || m_owner._0024iGC() || m_charOwner._0024kkC())
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		return ActorBufTargetFilter._0024vT(_0024wdA(), m_charOwner, m_conf.FuncParams.get_Item(0), m_conf.FuncParams.get_Item(1), m_conf.FuncParams.get_Item(2), p6: true, (BattleActorChar battleActorChar) =>
		{
			if (battleActorChar == null || battleActorChar._0024iGC() || battleActorChar._0024kkC() || battleActorChar._0024oGC() == null || battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
			{
				return false;
			}
			return BattleTeamTypeRelationship._0024bYA(m_owner, battleActorChar) || (!battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport) && !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune));
		}, null, p1);
	}

	private bool _0024tgA(BattleActorChar p1)
	{
		if (p1 == null || p1._0024iGC() || p1._0024kkC() || p1._0024oGC() == null || p1._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive))
		{
			return false;
		}
		if (!BattleTeamTypeRelationship._0024bYA(m_owner, p1))
		{
			if (!p1._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !p1._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
			{
				return !p1._0024xhC(FightLogicFlag.FightLogicFlag_NonNormalWithOtherCharacterInEffectTargetsByEnemyImmune);
			}
			return false;
		}
		return true;
	}

	private void _0024TgA(List<BattleActorChar> p1, BattleGrid p2, BattleGrid p3, Dictionary<BattleActorChar, Grid2D> p4)
	{
		p4.Clear();
		if (p2 == null || p3 == null)
		{
			return;
		}
		Grid2D grid2D = Grid2D._0024KFb(p3._0024DH(), p2._0024DH());
		if (grid2D.X == 0 == (grid2D.Y == 0))
		{
			return;
		}
		Grid2D p5 = new Grid2D(Math.Sign(grid2D.X) * m_conf.FuncParams.get_Item(7), Math.Sign(grid2D.Y) * m_conf.FuncParams.get_Item(7));
		foreach (BattleActorChar item in p1)
		{
			p4.set_Item(item, Grid2D._0024kFb(item._0024GGC(), p5));
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024mp.Clear();
		_0024Mp.Clear();
	}
}
