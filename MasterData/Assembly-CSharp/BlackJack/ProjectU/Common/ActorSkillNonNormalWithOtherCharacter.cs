using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithOtherCharacter : ActorSkillNonNormalWithOtherCharacterBase
{
	[CompilerGenerated]
	private int _0024TO;

	[CompilerGenerated]
	private int _0024uO;

	[CompilerGenerated]
	private int _0024UO;

	[CompilerGenerated]
	private bool _0024vO;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024VO;

	[CompilerGenerated]
	private int _0024wO;

	[CompilerGenerated]
	private int _0024WO;

	public int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024TO;
		}
		[CompilerGenerated]
		private set
		{
			_0024TO = value;
		}
	}

	public int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024uO;
		}
		[CompilerGenerated]
		private set
		{
			_0024uO = value;
		}
	}

	public int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024UO;
		}
		[CompilerGenerated]
		private set
		{
			_0024UO = value;
		}
	}

	public bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024vO;
		}
		[CompilerGenerated]
		private set
		{
			_0024vO = value;
		}
	}

	public int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024VO;
		}
		[CompilerGenerated]
		private set
		{
			_0024VO = value;
		}
	}

	public int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024wO;
		}
		[CompilerGenerated]
		private set
		{
			_0024wO = value;
		}
	}

	public int AddMeAndPassengerToTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024WO;
		}
		[CompilerGenerated]
		private set
		{
			_0024WO = value;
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

	protected override void _0024tSC()
	{
		base._0024tSC();
		List<BattleActorChar> list = _0024OFA();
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

	public override List<BattleActorChar> _0024mtC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = base._0024mtC(_1, _1, _1);
		Grid2D? grid2D = null;
		if (_1 != null)
		{
			Grid2D value = Grid2D._0024Efb(_1._0024DH(), m_owner._0024lFC());
			value.m_x = Math.Sign(value.m_x);
			value.m_y = Math.Sign(value.m_y);
			grid2D = value;
		}
		foreach (BattleActorChar item in _0024OFA(grid2D))
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<BattleActorChar> _0024OFA(Grid2D? _1 = null)
	{
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar battleActorChar) => !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && battleActorChar._0024gFC() == m_owner._0024gFC();
		}
		if ((PreferMode == 2 || PreferMode == 3) && TargetMax == 2)
		{
			return ActorSkillHelper._0024DFA(this, PreferMode, m_targetPredicate, _1);
		}
		return ActorBufTargetFilter._0024hBA(m_env._0024gQC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, _1: false, m_targetPredicate, null);
	}

	protected override void _0024wSC(bool _1)
	{
		_0024dTC();
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024EGC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected virtual void _0024dTC()
	{
		if (PreferMode == 0)
		{
			base._0024wSC(IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1)
		{
			if (!ActorSkillHelper._0024dFA(this, m_targetsPassiveMove, IsHideTarget))
			{
				base._0024wSC(IsHideTarget);
			}
		}
		else if (PreferMode == 2 && TargetMax == 2)
		{
			List<BattleActorChar> list = ActorSkillHelper._0024eFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list.Count > 0)
			{
				ActorSkillHelper._0024CFA(this, list, IsHideTarget);
			}
		}
		else if (PreferMode == 3 && TargetMax == 2)
		{
			List<BattleActorChar> list2 = ActorSkillHelper._0024EFA(this, m_targetsPassiveMove, IsHideTarget);
			if (list2.Count > 0)
			{
				ActorSkillHelper._0024CFA(this, list2, IsHideTarget);
			}
		}
	}
}
