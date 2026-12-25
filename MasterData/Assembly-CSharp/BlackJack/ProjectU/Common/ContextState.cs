using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ContextState
{
	[CompilerGenerated]
	private ActorSkillBase _0024DV;

	[CompilerGenerated]
	private AttackInfo _0024eV;

	[CompilerGenerated]
	private ActorBufBase _0024EV;

	public ActorSkillBase TriggeredSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024DV;
		}
		[CompilerGenerated]
		set
		{
			_0024DV = value;
		}
	}

	public AttackInfo CurAttackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024eV;
		}
		[CompilerGenerated]
		set
		{
			_0024eV = value;
		}
	}

	public ActorBufBase TriggerBuff
	{
		[CompilerGenerated]
		get
		{
			return _0024EV;
		}
		[CompilerGenerated]
		set
		{
			_0024EV = value;
		}
	}
}
