using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTractionWithOtherCharacter : ActorSkillTraction
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	[CompilerGenerated]
	private int _0024mp;

	[CompilerGenerated]
	private int _0024Mp;

	[CompilerGenerated]
	private int _0024np;

	[CompilerGenerated]
	private bool _0024Np;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024op;

	[CompilerGenerated]
	private int _0024Op;

	[CompilerGenerated]
	private int _0024pp;

	protected int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024mp;
		}
		[CompilerGenerated]
		private set
		{
			_0024mp = value;
		}
	}

	protected int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024Mp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Mp = value;
		}
	}

	protected int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024np;
		}
		[CompilerGenerated]
		private set
		{
			_0024np = value;
		}
	}

	protected bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024Np;
		}
		[CompilerGenerated]
		private set
		{
			_0024Np = value;
		}
	}

	protected int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024op;
		}
		[CompilerGenerated]
		private set
		{
			_0024op = value;
		}
	}

	protected int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024Op;
		}
		[CompilerGenerated]
		private set
		{
			_0024Op = value;
		}
	}

	protected int AddMeAndPassengerToTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024pp;
		}
		[CompilerGenerated]
		private set
		{
			_0024pp = value;
		}
	}

	public ActorSkillTractionWithOtherCharacter(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		TargetSelectRange = m_conf.FuncParams.get_Item(5);
		TargetFilterId = m_conf.FuncParams.get_Item(6);
		TargetMax = m_conf.FuncParams.get_Item(7);
		IsHideTarget = m_conf.FuncParams.get_Item(8) == 1;
		PreferMode = m_conf.FuncParams.get_Item(9);
		BuffIdForPassenger = m_conf.FuncParams.get_Item(10);
		AddMeAndPassengerToTarget = ((m_conf.FuncParams.Count > 11) ? m_conf.FuncParams.get_Item(11) : 0);
	}

	protected override void _0024uoC()
	{
		base._0024uoC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024EbC());
		}
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar battleActorChar) => !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && battleActorChar._0024kbC() == m_owner._0024kbC();
		}
		List<BattleActorChar> list = ActorBufTargetFilter._0024uT(m_env._0024JmC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, _1: false, m_targetPredicate, null);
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

	protected override void _0024ZoC(bool _1)
	{
		if (PreferMode == 0)
		{
			ActorSkillHelper._0024EFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1 && !ActorSkillHelper._0024fFA(this, m_targetsPassiveMove, IsHideTarget))
		{
			ActorSkillHelper._0024EFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024jcC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_targetsPassiveMove.Clear();
	}
}
