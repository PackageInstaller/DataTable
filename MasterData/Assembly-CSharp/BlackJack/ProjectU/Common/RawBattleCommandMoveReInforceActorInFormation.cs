using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024zGA;

	[CompilerGenerated]
	private int _0024ZGA;

	public int SkillId1
	{
		[CompilerGenerated]
		get
		{
			return _0024zGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zGA = value;
		}
	}

	public int SkillId2
	{
		[CompilerGenerated]
		get
		{
			return _0024ZGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZGA = value;
		}
	}

	public RawBattleCommandMoveReInforceActorInFormation(ControllerId _1, int _1, int _1)
		: base(_1, BattleCommandType.MoveReInforceActorInFormation)
	{
		SkillId1 = _1;
		SkillId2 = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} SkillId1:{SkillId1} SkillId2:{SkillId2}";
	}
}
