using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FightCtx
{
	[CompilerGenerated]
	private BattleActionStage _0024qv;

	[CompilerGenerated]
	private AttackStage _0024Qv;

	[CompilerGenerated]
	private CooperateAttackStage _0024rv;

	[CompilerGenerated]
	private ActorSkillBase _0024Rv;

	[CompilerGenerated]
	private ActorSkillBase _0024sv;

	[CompilerGenerated]
	private ActorSkillBase _0024Sv;

	[CompilerGenerated]
	private BattleActorChar _0024tv;

	[CompilerGenerated]
	private AttackInfo _0024Tv;

	[CompilerGenerated]
	private bool _0024uv;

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
	private bool _0024Uv;

	[CompilerGenerated]
	private int _0024vv;

	public ActorPropSnapShotInfoBeforeCaskSkill ActorPropSnapShot = new ActorPropSnapShotInfoBeforeCaskSkill();

	public List<BattleActorBase> ListActorRevived = new List<BattleActorBase>();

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
						return actorBufTriggerable._0024nFC();
					}
					if (item.TriggeredSkill != null)
					{
						return item.TriggeredSkill._0024ZeA();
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
			return _0024qv;
		}
		[CompilerGenerated]
		set
		{
			_0024qv = value;
		}
	}

	public AttackStage AttackStage
	{
		[CompilerGenerated]
		get
		{
			return _0024Qv;
		}
		[CompilerGenerated]
		set
		{
			_0024Qv = value;
		}
	}

	public CooperateAttackStage CooperateAttackStage
	{
		[CompilerGenerated]
		get
		{
			return _0024rv;
		}
		[CompilerGenerated]
		set
		{
			_0024rv = value;
		}
	}

	public ActorSkillBase ActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024Rv;
		}
		[CompilerGenerated]
		set
		{
			_0024Rv = value;
		}
	}

	public ActorSkillBase ActionInitiatorActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024sv;
		}
		[CompilerGenerated]
		set
		{
			_0024sv = value;
		}
	}

	public ActorSkillBase CurSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024Sv;
		}
		[CompilerGenerated]
		set
		{
			_0024Sv = value;
		}
	}

	public BattleActorChar ActionInitiator
	{
		[CompilerGenerated]
		get
		{
			return _0024tv;
		}
		[CompilerGenerated]
		set
		{
			_0024tv = value;
		}
	}

	public AttackInfo ActiveSkillAttackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Tv;
		}
		[CompilerGenerated]
		set
		{
			_0024Tv = value;
		}
	}

	public bool IsMirrorSkillCasting
	{
		[CompilerGenerated]
		get
		{
			return _0024uv;
		}
		[CompilerGenerated]
		set
		{
			_0024uv = value;
		}
	}

	public bool ActionInitiatorIsTurnBackTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Uv;
		}
		[CompilerGenerated]
		set
		{
			_0024Uv = value;
		}
	}

	public int ActionInitiatorBloodCost
	{
		[CompilerGenerated]
		get
		{
			return _0024vv;
		}
		[CompilerGenerated]
		set
		{
			_0024vv = value;
		}
	}

	public void _0024MyA()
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
		TeleportToFarPassThrough._0024KyA();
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

	public void _0024nyA(AttackInfo _1)
	{
		if (_1.m_srcActor != null)
		{
			if (!MapPassiveSkillAttackInfos.TryGetValue(_1.m_srcActor._0024EbC(), out var value))
			{
				MapPassiveSkillAttackInfos.Add(_1.m_srcActor._0024EbC(), _1);
				value = _1;
			}
			else
			{
				value._0024VyA(_1);
			}
		}
	}

	public void _0024NyA(ActorBufBase _1)
	{
		ContextState item = new ContextState
		{
			TriggerBuff = _1
		};
		ContextStateStack.Push(item);
	}

	public bool _0024oyA(ActorBufBase _1)
	{
		return ContextStateStack.Pop().TriggerBuff == _1;
	}

	public ContextState _0024OyA()
	{
		return ContextStateStack.Peek();
	}

	public bool _0024pyA(int _1)
	{
		foreach (ContextState item in ContextStateStack)
		{
			ActorSkillBase triggeredSkill = item.TriggeredSkill;
			if (triggeredSkill != null && triggeredSkill._0024AoC() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024PyA(BattleActorBase _1)
	{
		if (!ListActorPosChangeAfterActionExec.Contains(_1))
		{
			ListActorPosChangeAfterActionExec.Add(_1);
		}
	}

	public void _0024qyA(DamageInfo _1)
	{
		if (_1 != null && !ListDeadDamageInfo.Contains(_1) && (_1.m_damageFlag & 0x10) == 16)
		{
			ListDeadDamageInfo.Add(_1);
		}
	}

	public void _0024QyA(AttackInfo _1)
	{
		if (!ActiveSkillAttackInfoList.Contains(_1))
		{
			ActiveSkillAttackInfoList.Add(_1);
		}
	}

	public void _0024ryA(AttackInfo _1)
	{
		if (!PassiveSkillAttackInfoList.Contains(_1))
		{
			PassiveSkillAttackInfoList.Add(_1);
		}
	}

	public void _0024RyA(BattleActorBase _1)
	{
		if (!ListActorRevived.Contains(_1))
		{
			ListActorRevived.Add(_1);
		}
	}

	public void _0024syA(BattleActorBase _1)
	{
		ListActorRevived.Remove(_1);
	}
}
