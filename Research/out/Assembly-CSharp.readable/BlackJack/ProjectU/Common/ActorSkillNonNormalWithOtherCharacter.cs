using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacter : ActorSkillNonNormalWithOtherCharacterBase
{
	[CompilerGenerated]
	private int _0024cp;

	[CompilerGenerated]
	private int _0024Cp;

	[CompilerGenerated]
	private int _0024dp;

	[CompilerGenerated]
	private bool _0024Dp;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024ep;

	[CompilerGenerated]
	private int _0024Ep;

	[CompilerGenerated]
	private int _0024fp;

	public int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024cp;
		}
		[CompilerGenerated]
		private set
		{
			_0024cp = value;
		}
	}

	public int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024Cp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Cp = value;
		}
	}

	public int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024dp;
		}
		[CompilerGenerated]
		private set
		{
			_0024dp = value;
		}
	}

	public bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024Dp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Dp = value;
		}
	}

	public int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024ep;
		}
		[CompilerGenerated]
		private set
		{
			_0024ep = value;
		}
	}

	public int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024Ep;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ep = value;
		}
	}

	public int AddMeAndPassengerToTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024fp;
		}
		[CompilerGenerated]
		private set
		{
			_0024fp = value;
		}
	}

	public ActorSkillNonNormalWithOtherCharacter(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		TargetSelectRange = m_conf.FuncParams.get_Item(0);
		TargetFilterId = m_conf.FuncParams.get_Item(1);
		TargetMax = m_conf.FuncParams.get_Item(2);
		IsHideTarget = m_conf.FuncParams.get_Item(3) == 1;
		PreferMode = m_conf.FuncParams.get_Item(4);
		BuffIdForPassenger = m_conf.FuncParams.get_Item(5);
		AddMeAndPassengerToTarget = ((m_conf.FuncParams.Count > 6) ? m_conf.FuncParams.get_Item(6) : 0);
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		List<BattleActorChar> list = _0024agA();
		m_targetsPassiveMove.AddRange(list);
		if (AddMeAndPassengerToTarget != 1)
		{
			return;
		}
		if (!m_skillPipeTargetList.Contains(m_owner))
		{
			m_skillPipeTargetList.Add(m_owner);
		}
		foreach (BattleActorChar item in list)
		{
			if (!m_skillPipeTargetList.Contains(item))
			{
				m_skillPipeTargetList.Add(item);
			}
		}
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = base._0024muC(p1, p2, p3);
		Grid2D? p4 = null;
		if (p2 != null)
		{
			Grid2D value = Grid2D._0024KFb(p2._0024DH(), m_owner._0024GGC());
			value.m_x = Math.Sign(value.m_x);
			value.m_y = Math.Sign(value.m_y);
			p4 = value;
		}
		foreach (BattleActorChar item in _0024agA(p4))
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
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
		Grid2D grid2D = Grid2D._0024KFb(p1._0024DH(), m_owner._0024GGC());
		grid2D = new Grid2D(Math.Sign(grid2D.X), Math.Sign(grid2D.Y));
		List<BattleActorChar> list = _0024agA(grid2D);
		HashSet<BattleActorChar> placedTargets = new HashSet<BattleActorChar>();
		HashSet<BattleGrid> reservedGrids = new HashSet<BattleGrid> { ownerDestination };
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			if (item != null && item != m_owner && !item._0024iGC() && !item._0024kkC())
			{
				BattleGrid battleGrid = null;
				if (PreferMode == 1 && TargetMax == 1 && list.Count == 1 && Math.Abs(grid2D.X) + Math.Abs(grid2D.Y) == 1)
				{
					battleGrid = m_env._0024ZUC(Grid2D._0024KFb(ownerDestination._0024DH(), grid2D));
				}
				else if ((PreferMode == 2 || PreferMode == 3) && TargetMax == 2)
				{
					battleGrid = m_env._0024ZUC(Grid2D._0024KFb(Grid2D._0024kFb(ownerDestination._0024DH(), item._0024GGC()), m_owner._0024GGC()));
				}
				else if (PreferMode != 0 && (PreferMode != 1 || TargetMax != 1))
				{
					continue;
				}
				if (_0024ZFA(item, battleGrid, ownerDestination, placedTargets, reservedGrids))
				{
					destinations.set_Item(item, battleGrid);
					placedTargets.Add(item);
					reservedGrids.Add(battleGrid);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		foreach (BattleActorChar target in list2)
		{
			GridUtility._0024ef(m_env._0024ERC()._0024ked(), ownerDestination._0024DH(), 1, (BattleGrid battleGrid2) =>
			{
				if (!_0024ZFA(target, battleGrid2, ownerDestination, placedTargets, reservedGrids))
				{
					return false;
				}
				destinations.set_Item(target, battleGrid2);
				reservedGrids.Add(battleGrid2);
				return true;
			});
		}
		foreach (BattleActorChar item2 in list2)
		{
			if (!destinations.ContainsKey(item2) && item2._0024oGC() != null)
			{
				destinations.set_Item(item2, item2._0024oGC());
			}
		}
		return destinations;
	}

	private bool _0024ZFA(BattleActorChar p1, BattleGrid p2, BattleGrid p3, HashSet<BattleActorChar> p4, HashSet<BattleGrid> p5)
	{
		if (p2 == null || p5.Contains(p2) || !p2._0024gH(p1._0024jI()))
		{
			return false;
		}
		BattleActorChar battleActorChar = p2._0024JH();
		if (battleActorChar != null && !p4.Contains(battleActorChar))
		{
			if (battleActorChar == m_owner)
			{
				return p3 != m_owner._0024oGC();
			}
			return false;
		}
		return true;
	}

	protected List<BattleActorChar> _0024agA(Grid2D? p1 = null)
	{
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar battleActorChar) => !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && battleActorChar._0024BGC() == m_owner._0024BGC();
		}
		if ((PreferMode == 2 || PreferMode == 3) && TargetMax == 2)
		{
			return ActorSkillHelper._0024jFA(this, PreferMode, m_targetPredicate, p1);
		}
		return ActorBufTargetFilter._0024vT(m_env._0024ERC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, p6: false, m_targetPredicate, null, null, p1);
	}

	protected override void _0024wTC(bool p1)
	{
		_0024DUC();
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024AHC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected virtual void _0024DUC()
	{
		if (PreferMode == 0)
		{
			base._0024wTC(IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1)
		{
			if (!ActorSkillHelper._0024IFA(this, m_targetsPassiveMove, IsHideTarget))
			{
				base._0024wTC(IsHideTarget);
			}
		}
		else if (PreferMode == 2 && TargetMax == 2)
		{
			List<BattleActorChar> list = ActorSkillHelper._0024JFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list.Count > 0)
			{
				ActorSkillHelper._0024iFA(this, list, IsHideTarget);
			}
		}
		else if (PreferMode == 3 && TargetMax == 2)
		{
			List<BattleActorChar> list2 = ActorSkillHelper._0024kFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list2.Count > 0)
			{
				ActorSkillHelper._0024iFA(this, list2, IsHideTarget);
			}
		}
	}
}
