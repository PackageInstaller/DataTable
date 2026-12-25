using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FightCtx
{
	[CompilerGenerated]
	private int _0024bvA;

	[CompilerGenerated]
	private BattleActionStage _0024fV;

	[CompilerGenerated]
	private AttackStage _0024FV;

	[CompilerGenerated]
	private CooperateAttackStage _0024gV;

	[CompilerGenerated]
	private ActorSkillBase _0024GV;

	[CompilerGenerated]
	private ActorSkillBase _0024hV;

	[CompilerGenerated]
	private ActorSkillBase _0024HV;

	[CompilerGenerated]
	private BattleActorChar _0024iV;

	[CompilerGenerated]
	private AttackInfo _0024IV;

	[CompilerGenerated]
	private bool _0024jV;

	public Dictionary<int, AttackInfo> MapPassiveSkillAttackInfos = new Dictionary<int, AttackInfo>();

	public Stack<ContextState> ContextStateStack = new Stack<ContextState>();

	public List<BattleActorBase> ListActorPosChangeAfterActionExec = new List<BattleActorBase>();

	public bool CanHandlePosChange;

	public List<DamageInfo> ListDeadDamageInfo = new List<DamageInfo>();

	public List<AttackInfo> ActiveSkillAttackInfoList = new List<AttackInfo>();

	public List<AttackInfo> PassiveSkillAttackInfoList = new List<AttackInfo>();

	public TeleportToFarPassThroughInfo TeleportToFarPassThrough = new TeleportToFarPassThroughInfo();

	public readonly Dictionary<int, int> SkillMoveDistanceByActor = new Dictionary<int, int>();

	[CompilerGenerated]
	private bool _0024JV;

	[CompilerGenerated]
	private int _0024kV;

	public ActorPropSnapShotInfoBeforeCaskSkill ActorPropSnapShot = new ActorPropSnapShotInfoBeforeCaskSkill();

	public List<BattleActorBase> ListActorRevived = new List<BattleActorBase>();

	public int FightCmdSequence
	{
		[CompilerGenerated]
		get
		{
			return _0024bvA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bvA = value;
		}
	}

	public ActorSkillBase CurrentContextSkill
	{
		get
		{
			foreach (ContextState item in ContextStateStack)
			{
				if (item.TriggeredSkill != null)
				{
					return item.TriggeredSkill;
				}
			}
			return null;
		}
	}

	public ActorBufBase CurrentContextBuf
	{
		get
		{
			if (ContextStateStack.Count == 0)
			{
				return null;
			}
			return ContextStateStack.Peek().TriggerBuff;
		}
	}

	public AttackInfo CurrentAttackInfo
	{
		get
		{
			foreach (ContextState item in ContextStateStack)
			{
				if (item.TriggeredSkill != null)
				{
					return item.CurAttackInfo;
				}
			}
			return null;
		}
	}

	public List<BattleActorBase> CurrentAffectTargets
	{
		get
		{
			foreach (ContextState item in ContextStateStack)
			{
				if (item.TriggerBuff == null || !(item.TriggerBuff is ActorBufProvideExtraBufWhenAttachBuf))
				{
					if (item.TriggerBuff != null && item.TriggerBuff is ActorBufTriggerable actorBufTriggerable)
					{
						return actorBufTriggerable._0024hlC();
					}
					if (item.TriggeredSkill != null)
					{
						return item.TriggeredSkill._0024cEA();
					}
				}
			}
			return null;
		}
	}

	public BattleActionStage CurStage
	{
		[CompilerGenerated]
		get
		{
			return _0024fV;
		}
		[CompilerGenerated]
		set
		{
			_0024fV = value;
		}
	}

	public AttackStage AttackStage
	{
		[CompilerGenerated]
		get
		{
			return _0024FV;
		}
		[CompilerGenerated]
		set
		{
			_0024FV = value;
		}
	}

	public CooperateAttackStage CooperateAttackStage
	{
		[CompilerGenerated]
		get
		{
			return _0024gV;
		}
		[CompilerGenerated]
		set
		{
			_0024gV = value;
		}
	}

	public ActorSkillBase ActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024GV;
		}
		[CompilerGenerated]
		set
		{
			_0024GV = value;
		}
	}

	public ActorSkillBase ActionInitiatorActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024hV;
		}
		[CompilerGenerated]
		set
		{
			_0024hV = value;
		}
	}

	public ActorSkillBase CurSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024HV;
		}
		[CompilerGenerated]
		set
		{
			_0024HV = value;
		}
	}

	public BattleActorChar ActionInitiator
	{
		[CompilerGenerated]
		get
		{
			return _0024iV;
		}
		[CompilerGenerated]
		set
		{
			_0024iV = value;
		}
	}

	public AttackInfo ActiveSkillAttackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IV;
		}
		[CompilerGenerated]
		set
		{
			_0024IV = value;
		}
	}

	public bool IsMirrorSkillCasting
	{
		[CompilerGenerated]
		get
		{
			return _0024jV;
		}
		[CompilerGenerated]
		set
		{
			_0024jV = value;
		}
	}

	public bool ActionInitiatorIsTurnBackTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JV;
		}
		[CompilerGenerated]
		set
		{
			_0024JV = value;
		}
	}

	public int ActionInitiatorBloodCost
	{
		[CompilerGenerated]
		get
		{
			return _0024kV;
		}
		[CompilerGenerated]
		set
		{
			_0024kV = value;
		}
	}

	public void _0024GKB()
	{
		FightCmdSequence++;
	}

	public void _0024iYA()
	{
		CurStage = BattleActionStage.None;
		ActiveSkill = null;
		ActionInitiatorActiveSkill = null;
		CurSkill = null;
		ActionInitiator = null;
		ActiveSkillAttackInfo = null;
		MapPassiveSkillAttackInfos.Clear();
		AttackStage = AttackStage.NormalAttackStage_None;
		CooperateAttackStage = CooperateAttackStage.None;
		ContextStateStack.Clear();
		ListActorPosChangeAfterActionExec.Clear();
		CanHandlePosChange = true;
		ListDeadDamageInfo.Clear();
		ActiveSkillAttackInfoList.Clear();
		PassiveSkillAttackInfoList.Clear();
		TeleportToFarPassThrough._0024gYA();
		SkillMoveDistanceByActor.Clear();
		ActionInitiatorIsTurnBackTime = false;
		ActionInitiatorBloodCost = 0;
		BattleActorBase[] array = ListActorRevived.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i]._0024Oi();
		}
		ListActorRevived.Clear();
		IsMirrorSkillCasting = false;
	}

	public void _0024IYA(AttackInfo p1)
	{
		if (p1.m_srcActor != null)
		{
			if (!MapPassiveSkillAttackInfos.TryGetValue(p1.m_srcActor._0024wgC(), out var value))
			{
				MapPassiveSkillAttackInfos.Add(p1.m_srcActor._0024wgC(), p1);
				value = p1;
			}
			else
			{
				value._0024rYA(p1);
			}
		}
	}

	public void _0024jYA(ActorBufBase p1)
	{
		ContextState item = new ContextState
		{
			TriggerBuff = p1
		};
		ContextStateStack.Push(item);
	}

	public bool _0024JYA(ActorBufBase p1)
	{
		return ContextStateStack.Pop().TriggerBuff == p1;
	}

	public ContextState _0024kYA()
	{
		return ContextStateStack.Peek();
	}

	public bool _0024KYA(int p1)
	{
		foreach (ContextState item in ContextStateStack)
		{
			ActorSkillBase triggeredSkill = item.TriggeredSkill;
			if (triggeredSkill != null && triggeredSkill._0024wtC() == p1)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024lYA(BattleActorBase p1)
	{
		if (!ListActorPosChangeAfterActionExec.Contains(p1))
		{
			ListActorPosChangeAfterActionExec.Add(p1);
		}
	}

	public void _0024LYA(DamageInfo p1)
	{
		if (p1 != null && !ListDeadDamageInfo.Contains(p1) && (p1.m_damageFlag & 0x10) == 16)
		{
			ListDeadDamageInfo.Add(p1);
		}
	}

	public void _0024mYA(AttackInfo p1)
	{
		if (!ActiveSkillAttackInfoList.Contains(p1))
		{
			ActiveSkillAttackInfoList.Add(p1);
		}
	}

	public void _0024MYA(AttackInfo p1)
	{
		if (!PassiveSkillAttackInfoList.Contains(p1))
		{
			PassiveSkillAttackInfoList.Add(p1);
		}
	}

	public void _0024nYA(BattleActorBase p1)
	{
		if (!ListActorRevived.Contains(p1))
		{
			ListActorRevived.Add(p1);
		}
	}

	public void _0024NYA(BattleActorBase p1)
	{
		ListActorRevived.Remove(p1);
	}
}
