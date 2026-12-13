using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024chA;

	[CompilerGenerated]
	private int _0024ChA;

	public int SkillId1
	{
		[CompilerGenerated]
		get
		{
			return _0024chA;
		}
		[CompilerGenerated]
		private set
		{
			_0024chA = value;
		}
	}

	public int SkillId2
	{
		[CompilerGenerated]
		get
		{
			return _0024ChA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ChA = value;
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} SkillId1:{SkillId1} SkillId2:{SkillId2}";
	}
}
