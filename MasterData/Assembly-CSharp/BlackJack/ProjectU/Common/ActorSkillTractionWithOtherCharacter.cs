using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTractionWithOtherCharacter : ActorSkillTraction
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	[CompilerGenerated]
	private int _0024Gp;

	[CompilerGenerated]
	private int _0024hp;

	[CompilerGenerated]
	private int _0024Hp;

	[CompilerGenerated]
	private bool _0024ip;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024Ip;

	[CompilerGenerated]
	private int _0024jp;

	[CompilerGenerated]
	private int _0024Jp;

	protected int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024Gp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Gp = value;
		}
	}

	protected int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024hp;
		}
		[CompilerGenerated]
		private set
		{
			_0024hp = value;
		}
	}

	protected int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024Hp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Hp = value;
		}
	}

	protected bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024ip;
		}
		[CompilerGenerated]
		private set
		{
			_0024ip = value;
		}
	}

	protected int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024Ip;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ip = value;
		}
	}

	protected int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024jp;
		}
		[CompilerGenerated]
		private set
		{
			_0024jp = value;
		}
	}

	protected int AddMeAndPassengerToTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024Jp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Jp = value;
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

	protected override void _0024rSC()
	{
		base._0024rSC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024AFC());
		}
	}

	protected override void _0024tSC()
	{
		base._0024tSC();
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar battleActorChar) => !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && battleActorChar._0024gFC() == m_owner._0024gFC();
		}
		List<BattleActorChar> list = ActorBufTargetFilter._0024hBA(m_env._0024gQC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, _1: false, m_targetPredicate, null);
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

	protected override void _0024wSC(bool _1)
	{
		if (PreferMode == 0)
		{
			ActorSkillHelper._0024CFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1 && !ActorSkillHelper._0024dFA(this, m_targetsPassiveMove, IsHideTarget))
		{
			ActorSkillHelper._0024CFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024EGC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_targetsPassiveMove.Clear();
	}
}
