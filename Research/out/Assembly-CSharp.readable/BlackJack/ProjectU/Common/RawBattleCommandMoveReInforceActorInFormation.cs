using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024uhA;

	[CompilerGenerated]
	private int _0024UhA;

	public int SkillId1
	{
		[CompilerGenerated]
		get
		{
			return _0024uhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uhA = value;
		}
	}

	public int SkillId2
	{
		[CompilerGenerated]
		get
		{
			return _0024UhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UhA = value;
		}
	}

	public RawBattleCommandMoveReInforceActorInFormation(ControllerId p1, int p2, int p3)
		: base(p1, BattleCommandType.MoveReInforceActorInFormation)
	{
		SkillId1 = p2;
		SkillId2 = p3;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} SkillId1:{SkillId1} SkillId2:{SkillId2}";
	}
}
