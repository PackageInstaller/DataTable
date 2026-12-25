using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTractionWithOtherCharacter : ActorSkillTraction
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	[CompilerGenerated]
	private int _0024Qp;

	[CompilerGenerated]
	private int _0024rp;

	[CompilerGenerated]
	private int _0024Rp;

	[CompilerGenerated]
	private bool _0024sp;

	protected Predicate<BattleActorChar> m_targetPredicate;

	[CompilerGenerated]
	private int _0024Sp;

	[CompilerGenerated]
	private int _0024tp;

	[CompilerGenerated]
	private int _0024Tp;

	protected int TargetSelectRange
	{
		[CompilerGenerated]
		get
		{
			return _0024Qp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Qp = value;
		}
	}

	protected int TargetFilterId
	{
		[CompilerGenerated]
		get
		{
			return _0024rp;
		}
		[CompilerGenerated]
		private set
		{
			_0024rp = value;
		}
	}

	protected int TargetMax
	{
		[CompilerGenerated]
		get
		{
			return _0024Rp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Rp = value;
		}
	}

	protected bool IsHideTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024sp;
		}
		[CompilerGenerated]
		private set
		{
			_0024sp = value;
		}
	}

	protected int PreferMode
	{
		[CompilerGenerated]
		get
		{
			return _0024Sp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Sp = value;
		}
	}

	protected int BuffIdForPassenger
	{
		[CompilerGenerated]
		get
		{
			return _0024tp;
		}
		[CompilerGenerated]
		private set
		{
			_0024tp = value;
		}
	}

	protected int AddMeAndPassengerToTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024Tp;
		}
		[CompilerGenerated]
		private set
		{
			_0024Tp = value;
		}
	}

	public ActorSkillTractionWithOtherCharacter(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		TargetSelectRange = m_conf.FuncParams.get_Item(5);
		TargetFilterId = m_conf.FuncParams.get_Item(6);
		TargetMax = m_conf.FuncParams.get_Item(7);
		IsHideTarget = m_conf.FuncParams.get_Item(8) == 1;
		PreferMode = m_conf.FuncParams.get_Item(9);
		BuffIdForPassenger = m_conf.FuncParams.get_Item(10);
		AddMeAndPassengerToTarget = ((m_conf.FuncParams.Count > 11) ? m_conf.FuncParams.get_Item(11) : 0);
	}

	protected override void _0024QTC()
	{
		base._0024QTC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024wgC());
		}
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		if (m_targetPredicate == null)
		{
			m_targetPredicate = (BattleActorChar p1) => !p1._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) && p1._0024BGC() == m_owner._0024BGC();
		}
		List<BattleActorChar> list = ActorBufTargetFilter._0024vT(m_env._0024ERC(), m_charOwner, TargetSelectRange, TargetFilterId, TargetMax, p6: false, m_targetPredicate, null);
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

	protected override void _0024wTC(bool p1)
	{
		if (PreferMode == 0)
		{
			ActorSkillHelper._0024iFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		else if (PreferMode == 1 && TargetMax == 1 && m_targetsPassiveMove.Count == 1 && !ActorSkillHelper._0024IFA(this, m_targetsPassiveMove, IsHideTarget))
		{
			ActorSkillHelper._0024iFA(this, m_targetsPassiveMove, IsHideTarget);
		}
		if (BuffIdForPassenger <= 0)
		{
			return;
		}
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			item._0024AHC(BuffIdForPassenger, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_targetsPassiveMove.Clear();
	}
}
