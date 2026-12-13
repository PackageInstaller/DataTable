using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FightCtx
{
	[CompilerGenerated]
	private BattleActionStage _0024Tv;

	[CompilerGenerated]
	private AttackStage _0024uv;

	[CompilerGenerated]
	private CooperateAttackStage _0024Uv;

	[CompilerGenerated]
	private ActorSkillBase _0024vv;

	[CompilerGenerated]
	private ActorSkillBase _0024Vv;

	[CompilerGenerated]
	private ActorSkillBase _0024wv;

	[CompilerGenerated]
	private BattleActorChar _0024Wv;

	[CompilerGenerated]
	private AttackInfo _0024xv;

	[CompilerGenerated]
	private bool _0024Xv;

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
	private bool _0024yv;

	[CompilerGenerated]
	private int _0024Yv;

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
						return actorBufTriggerable._0024JkC();
					}
					if (item.TriggeredSkill != null)
					{
						return item.TriggeredSkill._0024XeA();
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
			return _0024Tv;
		}
		[CompilerGenerated]
		set
		{
			_0024Tv = value;
		}
	}

	public AttackStage AttackStage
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

	public CooperateAttackStage CooperateAttackStage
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

	public ActorSkillBase ActiveSkill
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

	public ActorSkillBase ActionInitiatorActiveSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024Vv;
		}
		[CompilerGenerated]
		set
		{
			_0024Vv = value;
		}
	}

	public ActorSkillBase CurSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024wv;
		}
		[CompilerGenerated]
		set
		{
			_0024wv = value;
		}
	}

	public BattleActorChar ActionInitiator
	{
		[CompilerGenerated]
		get
		{
			return _0024Wv;
		}
		[CompilerGenerated]
		set
		{
			_0024Wv = value;
		}
	}

	public AttackInfo ActiveSkillAttackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024xv;
		}
		[CompilerGenerated]
		set
		{
			_0024xv = value;
		}
	}

	public bool IsMirrorSkillCasting
	{
		[CompilerGenerated]
		get
		{
			return _0024Xv;
		}
		[CompilerGenerated]
		set
		{
			_0024Xv = value;
		}
	}

	public bool ActionInitiatorIsTurnBackTime
	{
		[CompilerGenerated]
		get
		{
			return _0024yv;
		}
		[CompilerGenerated]
		set
		{
			_0024yv = value;
		}
	}

	public int ActionInitiatorBloodCost
	{
		[CompilerGenerated]
		get
		{
			return _0024Yv;
		}
		[CompilerGenerated]
		set
		{
			_0024Yv = value;
		}
	}

	public void _0024oyA()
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
		TeleportToFarPassThrough._0024myA();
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

	public void _0024OyA(AttackInfo _1)
	{
		if (_1.m_srcActor != null)
		{
			if (!MapPassiveSkillAttackInfos.TryGetValue(_1.m_srcActor._0024AFC(), out var value))
			{
				MapPassiveSkillAttackInfos.Add(_1.m_srcActor._0024AFC(), _1);
				value = _1;
			}
			else
			{
				value._0024xyA(_1);
			}
		}
	}

	public void _0024pyA(ActorBufBase _1)
	{
		ContextState item = new ContextState
		{
			TriggerBuff = _1
		};
		ContextStateStack.Push(item);
	}

	public bool _0024PyA(ActorBufBase _1)
	{
		return ContextStateStack.Pop().TriggerBuff == _1;
	}

	public ContextState _0024qyA()
	{
		return ContextStateStack.Peek();
	}

	public bool _0024QyA(int _1)
	{
		foreach (ContextState item in ContextStateStack)
		{
			ActorSkillBase triggeredSkill = item.TriggeredSkill;
			if (triggeredSkill != null && triggeredSkill._0024XsC() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024ryA(BattleActorBase _1)
	{
		if (!ListActorPosChangeAfterActionExec.Contains(_1))
		{
			ListActorPosChangeAfterActionExec.Add(_1);
		}
	}

	public void _0024RyA(DamageInfo _1)
	{
		if (_1 != null && !ListDeadDamageInfo.Contains(_1) && (_1.m_damageFlag & 0x10) == 16)
		{
			ListDeadDamageInfo.Add(_1);
		}
	}

	public void _0024syA(AttackInfo _1)
	{
		if (!ActiveSkillAttackInfoList.Contains(_1))
		{
			ActiveSkillAttackInfoList.Add(_1);
		}
	}

	public void _0024SyA(AttackInfo _1)
	{
		if (!PassiveSkillAttackInfoList.Contains(_1))
		{
			PassiveSkillAttackInfoList.Add(_1);
		}
	}

	public void _0024tyA(BattleActorBase _1)
	{
		if (!ListActorRevived.Contains(_1))
		{
			ListActorRevived.Add(_1);
		}
	}

	public void _0024TyA(BattleActorBase _1)
	{
		ListActorRevived.Remove(_1);
	}
}
