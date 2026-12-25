using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024thA;

	[CompilerGenerated]
	private int _0024ThA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024thA;
		}
		[CompilerGenerated]
		private set
		{
			_0024thA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024ThA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ThA = value;
		}
	}

	public RawBattleCommandRemoveReInforceActorInFormation(ControllerId p1, int p2, int p3)
		: base(p1, BattleCommandType.RemoveReInforceActorInFormation)
	{
		CharId = p2;
		SkillId = p3;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} CharId:{CharId} SkillId:{SkillId}";
	}
}
