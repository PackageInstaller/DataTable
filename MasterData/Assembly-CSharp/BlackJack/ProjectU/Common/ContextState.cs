using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ContextState
{
	[CompilerGenerated]
	private ActorSkillBase _0024Ov;

	[CompilerGenerated]
	private AttackInfo _0024pv;

	[CompilerGenerated]
	private ActorBufBase _0024Pv;

	public ActorSkillBase TriggeredSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024Ov;
		}
		[CompilerGenerated]
		set
		{
			_0024Ov = value;
		}
	}

	public AttackInfo CurAttackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024pv;
		}
		[CompilerGenerated]
		set
		{
			_0024pv = value;
		}
	}

	public ActorBufBase TriggerBuff
	{
		[CompilerGenerated]
		get
		{
			return _0024Pv;
		}
		[CompilerGenerated]
		set
		{
			_0024Pv = value;
		}
	}
}
