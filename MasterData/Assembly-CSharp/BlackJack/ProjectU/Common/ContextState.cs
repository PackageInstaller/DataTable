using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ContextState
{
	[CompilerGenerated]
	private ActorSkillBase _0024sv;

	[CompilerGenerated]
	private AttackInfo _0024Sv;

	[CompilerGenerated]
	private ActorBufBase _0024tv;

	public ActorSkillBase TriggeredSkill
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

	public AttackInfo CurAttackInfo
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

	public ActorBufBase TriggerBuff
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
}
