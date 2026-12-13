using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacter : ActorSkillNonNormalWithOtherCharacterBase
{
	[CompilerGenerated]
	private int _0024zO;

	[CompilerGenerated]
	private int _0024ZO;

	[CompilerGenerated]
	private int _0024ap;

	[CompilerGenerated]
	private bool _0024Ap;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024bp;

	[CompilerGenerated]
	private int _0024Bp;

	[CompilerGenerated]
	private int _0024cp;

	public int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024zO;
		}
		[CompilerGenerated]
		private set
		{
			_0024zO = value;
		}
	}

	public int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZO;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZO = value;
		}
	}

	public int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024ap;
		}
		[CompilerGenerated]
		private set
		{
			_0024ap = value;
		}
	}

	public bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024Ap;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ap = value;
		}
	}

	public int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024bp;
		}
		[CompilerGenerated]
		private set
		{
			_0024bp = value;
		}
	}

	public int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024Bp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Bp = value;
		}
	}

	public int AddMeAndPassengerToTarget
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

	public ActorSkillNonNormalWithOtherCharacter(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		TargetSelectRange = m_conf.FuncParams.get_Item(0);
		TargetFilterId = m_conf.FuncParams.get_Item(1);
		TargetMax = m_conf.FuncParams.get_Item(2);
		IsHideTarget = m_conf.FuncParams.get_Item(3) == 1;
		PreferMode = m_conf.FuncParams.get_Item(4);
		BuffIdForPassenger = m_conf.FuncParams.get_Item(5);
		AddMeAndPassengerToTarget = ((m_conf.FuncParams.Count > 6) ? m_conf.FuncParams.get_Item(6) : 0);
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		List<BattleActorChar> list = _0024rFA();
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

	public override List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = base._0024POC(_1, _1, _1);
		Grid2D? grid2D = null;
		if (_1 != null)
		{
			Grid2D value = Grid2D._0024dfb(_1._0024dH(), m_owner._0024pbC());
			value.m_x = Math.Sign(value.m_x);
			value.m_y = Math.Sign(value.m_y);
			grid2D = value;
		}
		foreach (BattleActorChar item in _0024rFA(grid2D))
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<BattleActorChar> _0024rFA(Grid2D? _1 = null)
	{
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar battleActorChar) => !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && battleActorChar._0024kbC() == m_owner._0024kbC();
		}
		if ((PreferMode == 2 || PreferMode == 3) && TargetMax == 2)
		{
			return ActorSkillHelper._0024FFA(this, PreferMode, m_targetPredicate, _1);
		}
		return ActorBufTargetFilter._0024uT(m_env._0024JmC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, _1: false, m_targetPredicate, null);
	}

	protected override void _0024ZoC(bool _1)
	{
		_0024GpC();
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024jcC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected virtual void _0024GpC()
	{
		if (PreferMode == 0)
		{
			base._0024ZoC(IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1)
		{
			if (!ActorSkillHelper._0024fFA(this, m_targetsPassiveMove, IsHideTarget))
			{
				base._0024ZoC(IsHideTarget);
			}
		}
		else if (PreferMode == 2 && TargetMax == 2)
		{
			List<BattleActorChar> list = ActorSkillHelper._0024gFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list.Count > 0)
			{
				ActorSkillHelper._0024EFA(this, list, IsHideTarget);
			}
		}
		else if (PreferMode == 3 && TargetMax == 2)
		{
			List<BattleActorChar> list2 = ActorSkillHelper._0024GFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list2.Count > 0)
			{
				ActorSkillHelper._0024EFA(this, list2, IsHideTarget);
			}
		}
	}
}
